namespace Cinema_Assentos.Forms
{
    partial class CrudForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.FlowLayoutPanel barraAcoes;
        private System.Windows.Forms.FlowLayoutPanel editor;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Button salvarButton;
        private System.Windows.Forms.Button limparButton;
        private System.Windows.Forms.Button excluirButton;
        private System.Windows.Forms.Button exportarExcelButton;
        private System.Windows.Forms.Button exportarPdfButton;
        private System.Windows.Forms.Button fecharButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.barraAcoes = new System.Windows.Forms.FlowLayoutPanel();
            this.salvarButton = new System.Windows.Forms.Button();
            this.limparButton = new System.Windows.Forms.Button();
            this.excluirButton = new System.Windows.Forms.Button();
            this.exportarExcelButton = new System.Windows.Forms.Button();
            this.exportarPdfButton = new System.Windows.Forms.Button();
            this.fecharButton = new System.Windows.Forms.Button();
            this.editor = new System.Windows.Forms.FlowLayoutPanel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.barraAcoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // barraAcoes
            // 
            this.barraAcoes.Controls.Add(this.salvarButton);
            this.barraAcoes.Controls.Add(this.limparButton);
            this.barraAcoes.Controls.Add(this.excluirButton);
            this.barraAcoes.Controls.Add(this.exportarExcelButton);
            this.barraAcoes.Controls.Add(this.exportarPdfButton);
            this.barraAcoes.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraAcoes.Location = new System.Drawing.Point(0, 0);
            this.barraAcoes.Name = "barraAcoes";
            this.barraAcoes.Padding = new System.Windows.Forms.Padding(6);
            this.barraAcoes.Size = new System.Drawing.Size(785, 42);
            this.barraAcoes.TabIndex = 0;
            this.barraAcoes.Paint += new System.Windows.Forms.PaintEventHandler(this.barraAcoes_Paint);
            // 
            // salvarButton
            // 
            this.salvarButton.AutoSize = true;
            this.salvarButton.Location = new System.Drawing.Point(9, 9);
            this.salvarButton.Name = "salvarButton";
            this.salvarButton.Size = new System.Drawing.Size(75, 23);
            this.salvarButton.TabIndex = 0;
            this.salvarButton.Text = "Salvar";
            this.salvarButton.Click += new System.EventHandler(this.Save);
            // 
            // limparButton
            // 
            this.limparButton.AutoSize = true;
            this.limparButton.Location = new System.Drawing.Point(90, 9);
            this.limparButton.Name = "limparButton";
            this.limparButton.Size = new System.Drawing.Size(75, 23);
            this.limparButton.TabIndex = 1;
            this.limparButton.Text = "Limpar";
            this.limparButton.Click += new System.EventHandler(this.LimparClick);
            // 
            // excluirButton
            // 
            this.excluirButton.AutoSize = true;
            this.excluirButton.Location = new System.Drawing.Point(171, 9);
            this.excluirButton.Name = "excluirButton";
            this.excluirButton.Size = new System.Drawing.Size(75, 23);
            this.excluirButton.TabIndex = 2;
            this.excluirButton.Text = "Excluir";
            this.excluirButton.Click += new System.EventHandler(this.Delete);
            // 
            // exportarExcelButton
            // 
            this.exportarExcelButton.AutoSize = true;
            this.exportarExcelButton.Location = new System.Drawing.Point(252, 9);
            this.exportarExcelButton.Name = "exportarExcelButton";
            this.exportarExcelButton.Size = new System.Drawing.Size(95, 23);
            this.exportarExcelButton.TabIndex = 3;
            this.exportarExcelButton.Text = "Exportar Excel";
            this.exportarExcelButton.Click += new System.EventHandler(this.ExportarExcelClick);
            // 
            // exportarPdfButton
            // 
            this.exportarPdfButton.AutoSize = true;
            this.exportarPdfButton.Location = new System.Drawing.Point(353, 9);
            this.exportarPdfButton.Name = "exportarPdfButton";
            this.exportarPdfButton.Size = new System.Drawing.Size(89, 23);
            this.exportarPdfButton.TabIndex = 4;
            this.exportarPdfButton.Text = "Exportar PDF";
            this.exportarPdfButton.Click += new System.EventHandler(this.ExportarPdfClick);
            // 
            // fecharButton
            // 
            this.fecharButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fecharButton.AutoSize = true;
            this.fecharButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.fecharButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fecharButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.fecharButton.ForeColor = System.Drawing.Color.White;
            this.fecharButton.Location = new System.Drawing.Point(700, 6);
            this.fecharButton.Name = "fecharButton";
            this.fecharButton.Size = new System.Drawing.Size(70, 30);
            this.fecharButton.TabIndex = 5;
            this.fecharButton.Text = "Voltar";
            this.fecharButton.UseVisualStyleBackColor = false;
            this.fecharButton.Click += new System.EventHandler(this.FecharClick);
            // 
            // editor
            // 
            this.editor.AutoScroll = true;
            this.editor.Dock = System.Windows.Forms.DockStyle.Top;
            this.editor.Location = new System.Drawing.Point(0, 42);
            this.editor.Name = "editor";
            this.editor.Size = new System.Drawing.Size(785, 115);
            this.editor.TabIndex = 1;
            this.editor.WrapContents = false;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 157);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(785, 401);
            this.grid.TabIndex = 2;
            // 
            // CrudForm
            // 
            this.ClientSize = new System.Drawing.Size(785, 558);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.editor);
            this.Controls.Add(this.barraAcoes);
            this.Controls.Add(this.fecharButton);
            this.Name = "CrudForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cadastro";
            this.barraAcoes.ResumeLayout(false);
            this.barraAcoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}