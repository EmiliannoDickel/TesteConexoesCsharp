using System;
using System.Windows.Forms;

namespace Estudos_Consultas
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Server=DICKEL\SQLEXPRESS;Database=TreinamentoDb;Trusted_Connection=True;";
        private IProdutoRepository _produtoRepository;
        public Form1()
        {
            InitializeComponent();
        }
        #region MÉTODO AUXILIAR
        private void AtualizarGrid(object data)
        {
            grdProdutos.CurrentCellEndEdit -= sfDataGridProdutos_CurrentCellEndEdit;

            grdProdutos.DataSource = null;
            grdProdutos.DataSource = data;
            grdProdutos.CurrentCellEndEdit += sfDataGridProdutos_CurrentCellEndEdit;
        }
        #endregion

        #region EVENTOS DE BOTÕES DE CARREGAMENTO
        private void btnCarregarAdo_Click(object sender, EventArgs e)
        {
            try
            {
                _produtoRepository = new ConsultaAdoNet(connectionString);
                var produtos = _produtoRepository.PegarTodos();
                AtualizarGrid(produtos);
                MessageBox.Show($"Carregados {produtos.Count} produtos com ADO.NET.");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void btnCarregarDapper_Click(object sender, EventArgs e)
        {
            try
            {
                _produtoRepository = new ConsultaDapper(connectionString);
                var produtos = _produtoRepository.PegarTodos();
                AtualizarGrid(produtos);
                MessageBox.Show($"Carregados {produtos.Count} produtos com Dapper.");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void btnCarregarEF_Click(object sender, EventArgs e)
        {
            try
            {
                _produtoRepository = new ConsultaEntityFramework(connectionString);
                var produtos = _produtoRepository.PegarTodos();
                AtualizarGrid(produtos);
                MessageBox.Show($"Carregados {produtos.Count} produtos com Entity Framework 6.");
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }
        #endregion

        #region EVENTO PRINCIPAL DO GRID (EDIÇÃO)
        private void sfDataGridProdutos_CurrentCellEndEdit(object sender, Syncfusion.WinForms.DataGrid.Events.CurrentCellEndEditEventArgs e)
        {
            if (_produtoRepository == null)
            {
                MessageBox.Show("O repositório de dados não foi inicializado. Carregue os dados primeiro.");
                return;
            }

            if (e.DataRow.RowData is Produto produtoModificado)
            {
                try
                {
                    _produtoRepository.Salvar(produtoModificado);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao salvar a alteração no banco de dados: " + ex.Message);
                    AtualizarGrid(_produtoRepository.PegarTodos());
                }
            }
        }
        #endregion
    }
}