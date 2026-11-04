using SQLite;
using TDE3.Model;

namespace TDE3.ModelView
{
    // Classe base: controla o acesso ao banco de dados SQLite (um unico arquivo,
    // compartilhado pelos servicos de todas as tabelas)
    public abstract class CBancoBase
    {
        protected static SQLiteAsyncConnection _db;

        public async Task Init()
        {
            // Se a conexao com o banco de dados ja foi inicializada, nao faz nada
            if (_db != null)
                return;

            const string DatabaseFilename = "loja.db3";

            const SQLiteOpenFlags Flags =
                SQLite.SQLiteOpenFlags.ReadWrite |
                SQLite.SQLiteOpenFlags.Create |
                SQLite.SQLiteOpenFlags.SharedCache;

            string DatabasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

            _db = new SQLiteAsyncConnection(DatabasePath, Flags);

            // Cria as 4 tabelas no banco de dados SQLite
            await _db.CreateTableAsync<CCliente>();
            await _db.CreateTableAsync<CProduto>();
            await _db.CreateTableAsync<CCompra>();
            await _db.CreateTableAsync<CItemCompra>();
        }
    }
}
