using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudos_Consultas
{
    public interface IProdutoRepository
    {
        List<Produto> PegarTodos();
        void Salvar (Produto produto);
        void Excluir (int id);
    }
}
