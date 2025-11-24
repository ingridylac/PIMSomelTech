using System;
using System.Data.SqlClient;
using SomelTechDesktop.Models;

namespace SomelTechDesktop.Services
{
    public class IaLogService
    {
        private readonly DbService _db;

        public IaLogService(DbService db)
        {
            _db = db;
        }

        public void RegistrarIaLog(IaLog log)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(@"
                INSERT INTO IaLogs
                    (UsuarioId, ClienteId, Origem, Pergunta, Resposta, CustoToken)
                VALUES
                    (@UsuarioId, @ClienteId, @Origem, @Pergunta, @Resposta, @CustoToken);
            ", conn);

            cmd.Parameters.AddWithValue("@UsuarioId", (object?)log.UsuarioId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ClienteId", (object?)log.ClienteId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Origem", (object?)log.Origem ?? "DESKTOP");
            cmd.Parameters.AddWithValue("@Pergunta", log.Pergunta);
            cmd.Parameters.AddWithValue("@Resposta", log.Resposta);
            cmd.Parameters.AddWithValue("@CustoToken", (object?)log.CustoToken ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }
    }
}
