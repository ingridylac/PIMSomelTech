using System;
using System.Data.SqlClient;

namespace SomelTechDesktop.Services
{
    public class LogService
    {
        private readonly DbService _db;

        public LogService(DbService db)
        {
            _db = db;
        }

        public void RegistrarAcao(int usuarioId, string acao, string? detalhes = null)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(@"
                INSERT INTO SistemaLogs (UsuarioId, Acao, Detalhes)
                VALUES (@UsuarioId, @Acao, @Detalhes)", conn);

            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@Acao", acao);
            cmd.Parameters.AddWithValue("@Detalhes", (object?)detalhes ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }
    }
}
