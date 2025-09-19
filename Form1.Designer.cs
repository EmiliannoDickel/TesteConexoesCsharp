namespace Estudos_Consultas
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grdProdutos = new Syncfusion.WinForms.DataGrid.SfDataGrid();
            this.btnCarregarADO = new Syncfusion.WinForms.Controls.SfButton();
            this.btnCarregarDapper = new Syncfusion.WinForms.Controls.SfButton();
            this.btnCarregarEF = new Syncfusion.WinForms.Controls.SfButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdProdutos)).BeginInit();
            this.SuspendLayout();
            // 
            // grdProdutos
            // 
            this.grdProdutos.AccessibleName = "Table";
            this.grdProdutos.Location = new System.Drawing.Point(12, 12);
            this.grdProdutos.Name = "grdProdutos";
            this.grdProdutos.Size = new System.Drawing.Size(1244, 411);
            this.grdProdutos.TabIndex = 0;
            this.grdProdutos.CurrentCellEndEdit += new Syncfusion.WinForms.DataGrid.Events.CurrentCellEndEditEventHandler(this.sfDataGridProdutos_CurrentCellEndEdit);
            // 
            // btnCarregarADO
            // 
            this.btnCarregarADO.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnCarregarADO.Location = new System.Drawing.Point(12, 446);
            this.btnCarregarADO.Name = "btnCarregarADO";
            this.btnCarregarADO.Size = new System.Drawing.Size(388, 28);
            this.btnCarregarADO.TabIndex = 1;
            this.btnCarregarADO.Text = "ADO NET";
            this.btnCarregarADO.Click += new System.EventHandler(this.btnCarregarAdo_Click);
            // 
            // btnCarregarDapper
            // 
            this.btnCarregarDapper.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnCarregarDapper.Location = new System.Drawing.Point(432, 446);
            this.btnCarregarDapper.Name = "btnCarregarDapper";
            this.btnCarregarDapper.Size = new System.Drawing.Size(393, 28);
            this.btnCarregarDapper.TabIndex = 2;
            this.btnCarregarDapper.Text = "Dapper";
            this.btnCarregarDapper.Click += new System.EventHandler(this.btnCarregarDapper_Click);
            // 
            // btnCarregarEF
            // 
            this.btnCarregarEF.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnCarregarEF.Location = new System.Drawing.Point(928, 446);
            this.btnCarregarEF.Name = "btnCarregarEF";
            this.btnCarregarEF.Size = new System.Drawing.Size(328, 28);
            this.btnCarregarEF.TabIndex = 3;
            this.btnCarregarEF.Text = "Entity Framework";
            this.btnCarregarEF.Click += new System.EventHandler(this.btnCarregarEF_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1268, 527);
            this.Controls.Add(this.btnCarregarEF);
            this.Controls.Add(this.btnCarregarDapper);
            this.Controls.Add(this.btnCarregarADO);
            this.Controls.Add(this.grdProdutos);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.grdProdutos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Syncfusion.WinForms.DataGrid.SfDataGrid grdProdutos;
        private Syncfusion.WinForms.Controls.SfButton btnCarregarADO;
        private Syncfusion.WinForms.Controls.SfButton btnCarregarDapper;
        private Syncfusion.WinForms.Controls.SfButton btnCarregarEF;
    }
}

