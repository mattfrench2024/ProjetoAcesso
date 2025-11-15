using Microsoft.Data.SqlClient;

namespace ProjetoAcesso
{
    public static class Database
    {
        private const string ConnectionString =
    "Server=localhost;Database=ProjetoAcesso;User ID=sa;Password=root;TrustServerCertificate=True;";


        public static SqlConnection GetConnection()
            => new SqlConnection(ConnectionString);
    }
}
