using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SomelTechDesktop.Models;

namespace SomelTechDesktop.Services
{
    public class TicketService
    {
        private readonly DbService _db;

        public TicketService(DbService db)
        {
            _db = db;
        }

        public int CriarTicket(Ticket ticket)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(@"
                INSERT INTO Tickets 
                    (ClienteId, Titulo, Descricao, StatusId, Prioridade, Origem, UsuarioResponsavelId)
                VALUES
                    (@ClienteId, @Titulo, @Descricao, @StatusId, @Prioridade, @Origem, @UsuarioResponsavelId);

                SELECT SCOPE_IDENTITY();
            ", conn);

            cmd.Parameters.AddWithValue("@ClienteId", ticket.ClienteId);
            cmd.Parameters.AddWithValue("@Titulo", ticket.Titulo);
            cmd.Parameters.AddWithValue("@Descricao", (object?)ticket.Descricao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StatusId", ticket.StatusId);
            cmd.Parameters.AddWithValue("@Prioridade", (object?)ticket.Prioridade ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Origem", (object?)ticket.Origem ?? "DESKTOP");
            cmd.Parameters.AddWithValue("@UsuarioResponsavelId", (object?)ticket.UsuarioResponsavelId ?? DBNull.Value);

            object? result = cmd.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                throw new InvalidOperationException("Falha ao obter o ID do novo ticket.");

            // Converte de DECIMAL/BIGINT/INT para int com segurança
            int novoId = Convert.ToInt32(result);
            return novoId;
        }

        public void AtualizarStatus(int ticketId, int novoStatusId, int? usuarioResponsavelId = null)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(@"
                UPDATE Tickets
                   SET StatusId = @StatusId,
                       UsuarioResponsavelId = ISNULL(@UsuarioResponsavelId, UsuarioResponsavelId),
                       ResolvidoEm = CASE WHEN @StatusId IN (3,4) THEN GETDATE() ELSE ResolvidoEm END
                 WHERE TicketId = @TicketId;
            ", conn);

            cmd.Parameters.AddWithValue("@StatusId", novoStatusId);
            cmd.Parameters.AddWithValue("@TicketId", ticketId);
            cmd.Parameters.AddWithValue("@UsuarioResponsavelId",
                (object?)usuarioResponsavelId ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public List<Ticket> Listar(int? statusId = null, int? clienteId = null)
        {
            var lista = new List<Ticket>();

            using var conn = _db.GetConnection();
            conn.Open();

            var sql = @"
                SELECT TicketId, ClienteId, Titulo, Descricao, StatusId, CriadoEm,
                       ResolvidoEm, UsuarioResponsavelId, Prioridade, Origem
                  FROM Tickets
                 WHERE 1 = 1";

            if (statusId.HasValue)
                sql += " AND StatusId = @StatusId";

            if (clienteId.HasValue)
                sql += " AND ClienteId = @ClienteId";

            sql += " ORDER BY CriadoEm DESC;";

            using var cmd = new SqlCommand(sql, conn);

            if (statusId.HasValue)
                cmd.Parameters.AddWithValue("@StatusId", statusId.Value);

            if (clienteId.HasValue)
                cmd.Parameters.AddWithValue("@ClienteId", clienteId.Value);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                // Usa Convert.ToInt32 para aceitar INT, BIGINT ou DECIMAL
                int ticketIdVal = Convert.ToInt32(reader.GetValue(0));
                int clienteIdVal = Convert.ToInt32(reader.GetValue(1));

                int? usuarioRespId = null;
                if (!reader.IsDBNull(7))
                    usuarioRespId = Convert.ToInt32(reader.GetValue(7));

                lista.Add(new Ticket
                {
                    TicketId = ticketIdVal,
                    ClienteId = clienteIdVal,
                    Titulo = reader.GetString(2),
                    Descricao = reader.IsDBNull(3) ? null : reader.GetString(3),
                    StatusId = reader.GetInt32(4),
                    CriadoEm = reader.GetDateTime(5),
                    ResolvidoEm = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                    UsuarioResponsavelId = usuarioRespId,
                    Prioridade = reader.IsDBNull(8) ? (byte?)null : reader.GetByte(8),
                    Origem = reader.IsDBNull(9) ? null : reader.GetString(9)
                });
            }

            return lista;
        }

        public List<(int StatusId, string Nome)> ObterStatusTickets()
        {
            var lista = new List<(int, string)>();

            using var conn = _db.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(@"
                SELECT StatusId, Nome
                  FROM TicketStatus
                  ORDER BY StatusId;", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string nome = reader.GetString(1);
                lista.Add((id, nome));
            }

            return lista;
        }
    }
}
