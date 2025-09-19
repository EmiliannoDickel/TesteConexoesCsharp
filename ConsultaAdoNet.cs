using System.Collections.Generic;
using System.Data.SqlClient;

namespace Estudos_Consultas
{
    public class ConsultaAdoNet : IProdutoRepository
    {
        private readonly string _connectionString;

        public ConsultaAdoNet(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Excluir(int id)
        {
            using (var conexao = new SqlConnection(_connectionString))
            {
                conexao.Open();
                string sSql = "DELETE FROM Produtos WHERE Id = @Id";

                using (var comando = new SqlCommand(sSql, conexao))
                {
                    comando.Parameters.AddWithValue("@Id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<Produto> PegarTodos()
        {
            var produtos = new List<Produto>();

            using (var conexao = new SqlConnection(_connectionString))
            {
                var comando = new SqlCommand("SELECT id, Nome, Preco, Estoque FROM Produtos", conexao);
                conexao.Open();

                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var produto = new Produto
                        {
                            Id = (int)reader["Id"],
                            Nome = (string)reader["Nome"],
                            Preco = (decimal)reader["Preco"],
                            Estoque = (int)reader["Estoque"]
                        };
                        produtos.Add(produto);
                    }
                }
            }
            return produtos;
        }

        public void Salvar(Produto produto)
        {
            using (var conexao = new SqlConnection(_connectionString))
            {
                conexao.Open();
                string sSql;

                if (produto.Id == 0)
                {
                    sSql = "INSERT INTO Produtos (Nome, Preco, Estoque) VALUES (@Nome, @Preco, @Estoque)";
                }
                else
                {
                    sSql = "UPDATE Produtos SET Nome = @Nome, Preco = @Preco, Estoque = @Estoque WHERE Id = @Id";
                }

                using (var comando = new SqlCommand(sSql, conexao))
                {
                    if (produto.Id != 0)
                    {
                        comando.Parameters.AddWithValue("@Id", produto.Id);
                    }
                    comando.Parameters.AddWithValue("@Nome", produto.Nome);
                    comando.Parameters.AddWithValue("@Preco", produto.Preco);
                    comando.Parameters.AddWithValue("@Estoque", produto.Estoque);
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}
