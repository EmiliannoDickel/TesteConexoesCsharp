using Dapper;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace Estudos_Consultas
{
    public class ConsultaDapper : IProdutoRepository
    {
        private readonly string _connectionString;

        public ConsultaDapper(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void Excluir(int id)
        {
            using (var conexao = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Produtos WHERE Id = @Id";
                conexao.Execute(sql, new { Id = id });
            }
        }

        public List<Produto> PegarTodos()
        {
            using (var conexao = new SqlConnection(_connectionString))
            {
                return conexao.Query<Produto>("SELECT * FROM Produtos").ToList();
            }
        }

        public void Salvar(Produto produto)
        {
            using (var conexao = new SqlConnection(_connectionString))
            {
                if (produto.Id == 0)
                {
                    var sql = "INSERT INTO Produtos (Nome, Preco, Estoque) VALUES (@Nome, @Preco, @Estoque)";
                    conexao.Execute(sql, produto);
                }
                else
                {
                    string sql = "UPDATE Produtos SET Nome = @Nome, Preco = @Preco, Estoque = @Estoque WHERE Id = @Id;";
                    conexao.Execute(sql, produto);
                }
            }
        }

    }
}
