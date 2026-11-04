using TDE3.Model;

namespace TDE3.ModelView
{
    public class CProdutoService : CBancoBase
    {
        // Validacao de dados no back-end, antes de acessar o banco de dados
        private void Validar(CProduto p)
        {
            p.NomeProduto = (p.NomeProduto ?? "").Trim();
            p.Tipo = (p.Tipo ?? "").Trim();

            if (p.NomeProduto.Length == 0)
                throw new Exception("Informe o nome do produto.");
            if (p.NomeProduto.Length > 50)
                throw new Exception("O nome deve ter no maximo 50 caracteres.");
            if (p.Tipo.Length == 0)
                throw new Exception("Informe o tipo do produto.");
            if (p.Tipo.Length > 50)
                throw new Exception("O tipo deve ter no maximo 50 caracteres.");
            if (p.Preco <= 0)
                throw new Exception("O preco deve ser maior que zero.");
            if (p.QtdEstoque < 0)
                throw new Exception("O estoque nao pode ser negativo.");
        }

        public async Task<int> InsertProduto(CProduto p)
        {
            await Init();
            Validar(p);
            return await _db.InsertAsync(p);
        }

        public async Task<int> UpdateProduto(CProduto p)
        {
            await Init();
            if (await _db.FindAsync<CProduto>(p.CodigoProduto) == null)
                throw new Exception("Produto nao encontrado.");
            Validar(p);
            return await _db.UpdateAsync(p);
        }

        public async Task<int> DeleteProduto(CProduto p)
        {
            await Init();
            if (await _db.Table<CItemCompra>().Where(x => x.CodigoProduto == p.CodigoProduto).CountAsync() > 0)
                throw new Exception("Nao e possivel excluir: o produto esta em compras registradas.");
            return await _db.DeleteAsync(p);
        }

        public async Task<List<CProduto>> GetProdutos()
        {
            await Init();
            return await _db.Table<CProduto>().ToListAsync();
        }

        public async Task<List<CProduto>> ConsultarID(string query)
        {
            await Init();
            if (!int.TryParse(query, out int id))
                throw new Exception("O codigo deve ser numerico.");
            return await _db.QueryAsync<CProduto>("SELECT * FROM Produto WHERE CodigoProduto = ?", id);
        }

        public async Task<List<CProduto>> ConsultarNome(string query)
        {
            await Init();
            return await _db.QueryAsync<CProduto>("SELECT * FROM Produto WHERE NomeProduto LIKE ?", $"%{query}%");
        }
    }
}
