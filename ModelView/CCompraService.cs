using TDE3.Model;

namespace TDE3.ModelView
{
    // Trata as tabelas Compra e ItemCompra (a compra e seus itens)
    public class CCompraService : CBancoBase
    {
        // Validacao de dados no back-end, antes de acessar o banco de dados
        private async Task Validar(CCompra c, List<CItemCompra> itens)
        {
            if (c.CodigoCliente <= 0)
                throw new Exception("Selecione o cliente da compra.");
            if (await _db.FindAsync<CCliente>(c.CodigoCliente) == null)
                throw new Exception("Cliente nao encontrado.");
            if (c.DataCompra.Date > DateTime.Today)
                throw new Exception("A data da compra nao pode ser futura.");
            if (itens == null || itens.Count == 0)
                throw new Exception("Adicione ao menos um item na compra.");
            if (itens.Any(i => i.Quantidade <= 0))
                throw new Exception("A quantidade de cada item deve ser maior que zero.");
        }

        // Grava a compra e os itens numa transacao: recalcula valores e ajusta o estoque.
        private async Task Gravar(CCompra compra, List<CItemCompra> itens, bool novo)
        {
            await Init();
            await Validar(compra, itens);

            // Junta itens repetidos do mesmo produto
            var agrupados = itens.GroupBy(i => i.CodigoProduto)
                .Select(g => new CItemCompra { CodigoProduto = g.Key, Quantidade = g.Sum(x => x.Quantidade) })
                .ToList();

            await _db.RunInTransactionAsync(conn =>
            {
                // Edicao: devolve ao estoque os itens antigos e apaga-os
                if (!novo)
                {
                    foreach (var antigo in conn.Table<CItemCompra>().Where(i => i.CodigoCompra == compra.CodigoCompra).ToList())
                    {
                        var p = conn.Find<CProduto>(antigo.CodigoProduto);
                        if (p != null) { p.QtdEstoque += antigo.Quantidade; conn.Update(p); }
                    }
                    conn.Execute("DELETE FROM ItemCompra WHERE CodigoCompra = ?", compra.CodigoCompra);
                }

                decimal total = 0;
                foreach (var item in agrupados)
                {
                    var prod = conn.Find<CProduto>(item.CodigoProduto);
                    if (prod == null)
                        throw new Exception("Produto nao encontrado.");
                    if (item.Quantidade > prod.QtdEstoque)
                        throw new Exception($"Estoque insuficiente para '{prod.NomeProduto}' (disponivel: {prod.QtdEstoque}).");

                    prod.QtdEstoque -= item.Quantidade;
                    conn.Update(prod);

                    item.ValorParcial = prod.Preco * item.Quantidade;
                    total += item.ValorParcial;
                }

                compra.ValorTotal = total;
                if (novo) conn.Insert(compra);
                else conn.Update(compra);

                foreach (var item in agrupados)
                {
                    item.CodigoCompra = compra.CodigoCompra;
                    conn.Insert(item);
                }
            });
        }

        public Task InsertCompra(CCompra c, List<CItemCompra> itens) => Gravar(c, itens, true);

        public async Task UpdateCompra(CCompra c, List<CItemCompra> itens)
        {
            await Init();
            if (await _db.FindAsync<CCompra>(c.CodigoCompra) == null)
                throw new Exception("Compra nao encontrada.");
            await Gravar(c, itens, false);
        }

        // Exclui a compra e seus itens, devolvendo os produtos ao estoque
        public async Task DeleteCompra(CCompra c)
        {
            await Init();
            await _db.RunInTransactionAsync(conn =>
            {
                foreach (var item in conn.Table<CItemCompra>().Where(i => i.CodigoCompra == c.CodigoCompra).ToList())
                {
                    var p = conn.Find<CProduto>(item.CodigoProduto);
                    if (p != null) { p.QtdEstoque += item.Quantidade; conn.Update(p); }
                }
                conn.Execute("DELETE FROM ItemCompra WHERE CodigoCompra = ?", c.CodigoCompra);
                conn.Execute("DELETE FROM Compra WHERE CodigoCompra = ?", c.CodigoCompra);
            });
        }

        public async Task<List<CCompra>> GetCompras()
        {
            await Init();
            return await _db.Table<CCompra>().OrderByDescending(c => c.CodigoCompra).ToListAsync();
        }

        public async Task<List<CCompra>> ConsultarID(string query)
        {
            await Init();
            if (!int.TryParse(query, out int id))
                throw new Exception("O codigo deve ser numerico.");
            return await _db.QueryAsync<CCompra>("SELECT * FROM Compra WHERE CodigoCompra = ?", id);
        }

        public async Task<List<CItemCompra>> GetItens(int codigoCompra)
        {
            await Init();
            return await _db.Table<CItemCompra>().Where(i => i.CodigoCompra == codigoCompra).ToListAsync();
        }
    }
}
