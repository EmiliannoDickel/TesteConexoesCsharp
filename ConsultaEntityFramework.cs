using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Estudos_Consultas
{
    public class ConsultaEntityFramework : IProdutoRepository
    {
        private readonly string _connectionString;

        public ConsultaEntityFramework(string connectionString)
        {
            _connectionString = connectionString;
        }

        public class TreinamentoDbContext : DbContext
        {            
            public TreinamentoDbContext() : base("name=TreinamentoDbContext") { }

            public DbSet<Produto> Produtos { get; set; }
        }
        public void Excluir(int id)
        {
            using (var contexto = new TreinamentoDbContext())
            {
                var produto = contexto.Produtos.Find(id);
                if (produto != null)
                {
                    contexto.Produtos.Remove(produto);
                    contexto.SaveChanges();
                }
            }
        }

        public List<Produto> PegarTodos()
        {
            using (var contexto = new TreinamentoDbContext())
            {
                return contexto.Produtos.OrderBy(p => p.Nome).ToList();
            }
        }

        public void Salvar(Produto produto)
        {
            using (var contexto = new TreinamentoDbContext())
            {
                if (produto.Id == 0)
                {
                    contexto.Produtos.Add(produto);
                }
                else
                {
                    contexto.Entry(produto).State = EntityState.Modified;
                }
                contexto.SaveChanges();
            }
        }
    }
}
