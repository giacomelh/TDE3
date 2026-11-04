using TDE3.Model;

namespace TDE3.ModelView
{
    public class CClienteService : CBancoBase
    {
        // Validacao de dados no back-end, antes de acessar o banco de dados
        private async Task Validar(CCliente c)
        {
            c.Nome = (c.Nome ?? "").Trim();

            if (c.Nome.Length == 0)
                throw new Exception("Informe o nome do cliente.");
            if (c.Nome.Length > 50)
                throw new Exception("O nome deve ter no maximo 50 caracteres.");
            if (c.RG <= 0 || c.RG.ToString().Length > 10)
                throw new Exception("O RG deve conter de 1 a 10 digitos numericos.");

            // Telefone: DDD + numero (10 ou 11 digitos), gravado como (DD)NNNNN-NNNN
            string digitos = new string((c.Telefone ?? "").Where(char.IsDigit).ToArray());
            if (digitos.Length != 10 && digitos.Length != 11)
                throw new Exception("O telefone deve ter DDD + numero (10 ou 11 digitos).");

            c.Telefone = digitos.Length == 11
                ? $"({digitos.Substring(0, 2)}){digitos.Substring(2, 5)}-{digitos.Substring(7)}"
                : $"({digitos.Substring(0, 2)}){digitos.Substring(2, 4)}-{digitos.Substring(6)}";

            // RG nao pode repetir
            int repetidos = await _db.Table<CCliente>()
                .Where(x => x.RG == c.RG && x.CodigoCliente != c.CodigoCliente).CountAsync();
            if (repetidos > 0)
                throw new Exception("Ja existe um cliente cadastrado com este RG.");
        }

        public async Task<int> InsertCliente(CCliente c)
        {
            await Init();
            await Validar(c);
            return await _db.InsertAsync(c);
        }

        public async Task<int> UpdateCliente(CCliente c)
        {
            await Init();
            if (await _db.FindAsync<CCliente>(c.CodigoCliente) == null)
                throw new Exception("Cliente nao encontrado.");
            await Validar(c);
            return await _db.UpdateAsync(c);
        }

        public async Task<int> DeleteCliente(CCliente c)
        {
            await Init();
            if (await _db.Table<CCompra>().Where(x => x.CodigoCliente == c.CodigoCliente).CountAsync() > 0)
                throw new Exception("Nao e possivel excluir: o cliente possui compras registradas.");
            return await _db.DeleteAsync(c);
        }

        public async Task<List<CCliente>> GetClientes()
        {
            await Init();
            return await _db.Table<CCliente>().ToListAsync();
        }

        public async Task<List<CCliente>> ConsultarID(string query)
        {
            await Init();
            if (!int.TryParse(query, out int id))
                throw new Exception("O codigo deve ser numerico.");
            return await _db.QueryAsync<CCliente>("SELECT * FROM Cliente WHERE CodigoCliente = ?", id);
        }

        public async Task<List<CCliente>> ConsultarNome(string query)
        {
            await Init();
            return await _db.QueryAsync<CCliente>("SELECT * FROM Cliente WHERE Nome LIKE ?", $"%{query}%");
        }
    }
}
