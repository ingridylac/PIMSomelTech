using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SomelTechDesktop.Models;

namespace SomelTechDesktop.Services
{
    public class EquipmentService
    {
        private readonly DbService _db;

        public EquipmentService(DbService db)
        {
            _db = db;
        }

        // ===============================
        // LISTAR EQUIPAMENTOS DO CLIENTE
        // ===============================
        public List<EquipamentoCliente> GetEquipmentsByClient(long clienteId)
        {
            var lista = new List<EquipamentoCliente>();

            using (var conn = _db.GetConnection())
            {
                conn.Open();

                var sql = @"
                    SELECT EquipId,
                           ClienteId,
                           Tipo,
                           Modelo,
                           SerialNumber,
                           LoginPPPoE,
                           SenhaPPPoE,
                           Observacoes
                      FROM EquipamentosCliente
                     WHERE ClienteId = @ClienteId
                     ORDER BY EquipId DESC;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ClienteId", clienteId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var eq = new EquipamentoCliente
                            {
                                EquipId = reader.GetInt64(0),
                                ClienteId = reader.GetInt64(1),
                                Tipo = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Modelo = reader.IsDBNull(3) ? null : reader.GetString(3),
                                SerialNumber = reader.IsDBNull(4) ? null : reader.GetString(4),
                                LoginPPPoE = reader.IsDBNull(5) ? null : reader.GetString(5),
                                SenhaPPPoE = reader.IsDBNull(6) ? null : reader.GetString(6),
                                Observacoes = reader.IsDBNull(7) ? null : reader.GetString(7)
                            };

                            lista.Add(eq);
                        }
                    }
                }
            }

            return lista;
        }

        // ===============================
        // ADICIONAR EQUIPAMENTO
        // ===============================
        public long AddEquipment(EquipamentoCliente equip)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();

                var sql = @"
                    INSERT INTO EquipamentosCliente
                        (ClienteId, Tipo, Modelo, SerialNumber, LoginPPPoE, SenhaPPPoE, Observacoes)
                    OUTPUT INSERTED.EquipId
                    VALUES
                        (@ClienteId, @Tipo, @Modelo, @SerialNumber, @LoginPPPoE, @SenhaPPPoE, @Observacoes);";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ClienteId", equip.ClienteId);
                    cmd.Parameters.AddWithValue("@Tipo", (object?)equip.Tipo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Modelo", (object?)equip.Modelo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SerialNumber", (object?)equip.SerialNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@LoginPPPoE", (object?)equip.LoginPPPoE ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SenhaPPPoE", (object?)equip.SenhaPPPoE ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Observacoes", (object?)equip.Observacoes ?? DBNull.Value);

                    var novoId = (long)cmd.ExecuteScalar();
                    return novoId;
                }
            }
        }

        // ===============================
        // ATUALIZAR EQUIPAMENTO
        // ===============================
        public void UpdateEquipment(EquipamentoCliente equip)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();

                var sql = @"
                    UPDATE EquipamentosCliente
                       SET Tipo         = @Tipo,
                           Modelo       = @Modelo,
                           SerialNumber = @SerialNumber,
                           LoginPPPoE   = @LoginPPPoE,
                           SenhaPPPoE   = @SenhaPPPoE,
                           Observacoes  = @Observacoes
                     WHERE EquipId = @EquipId;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@EquipId", equip.EquipId);
                    cmd.Parameters.AddWithValue("@Tipo", (object?)equip.Tipo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Modelo", (object?)equip.Modelo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SerialNumber", (object?)equip.SerialNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@LoginPPPoE", (object?)equip.LoginPPPoE ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SenhaPPPoE", (object?)equip.SenhaPPPoE ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Observacoes", (object?)equip.Observacoes ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ===============================
        // EXCLUIR EQUIPAMENTO
        // ===============================
        public void DeleteEquipment(long equipId)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();

                var sql = @"
                    DELETE FROM EquipamentosCliente
                     WHERE EquipId = @EquipId;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@EquipId", equipId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
