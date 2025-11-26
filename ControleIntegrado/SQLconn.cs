using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;

namespace ControleIntegrado
{
    public class ItemLancamento
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }

        public override string ToString()
        {
            return this.Id.ToString();
        }
    }

    public class DalHelper
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["ControleDb"].ConnectionString;

        public List<ItemLancamento> GetLancamentos()
        {
            List<ItemLancamento> lista = new List<ItemLancamento>();
            string sql = "SELECT Id, Descricao, Valor, Data FROM Lancamentos ORDER BY Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new ItemLancamento
                            {
                                Id = (int)reader["Id"],
                                Descricao = (string)reader["Descricao"],
                                Valor = (decimal)reader["Valor"],
                                Data = (DateTime)reader["Data"]
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public ItemLancamento GetLancamentoPorId(int id)
        {
            string sql = "SELECT Id, Descricao, Valor, Data FROM Lancamentos WHERE Id = @Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ItemLancamento
                            {
                                Id = (int)reader["Id"],
                                Descricao = (string)reader["Descricao"],
                                Valor = (decimal)reader["Valor"],
                                Data = (DateTime)reader["Data"]
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void AddLancamento(ItemLancamento item)
        {
            string sql = "INSERT INTO Lancamentos (Descricao, Valor, Data) VALUES (@Descricao, @Valor, @Data)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Descricao", item.Descricao);
                    cmd.Parameters.AddWithValue("@Valor", item.Valor);
                    cmd.Parameters.AddWithValue("@Data", item.Data);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateLancamento(ItemLancamento item)
        {
            string sql = "UPDATE Lancamentos SET Descricao = @Descricao, Valor = @Valor, Data = @Data WHERE Id = @Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Descricao", item.Descricao);
                    cmd.Parameters.AddWithValue("@Valor", item.Valor);
                    cmd.Parameters.AddWithValue("@Data", item.Data);
                    cmd.Parameters.AddWithValue("@Id", item.Id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteLancamento(int id)
        {
            string sql = "DELETE FROM Lancamentos WHERE Id = @Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public decimal GetSaldoTotal()
        {
            string sql = "SELECT SUM(Valor) FROM Lancamentos";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        return (decimal)result;
                    }
                }
            }
            return 0;
        }
    }
}