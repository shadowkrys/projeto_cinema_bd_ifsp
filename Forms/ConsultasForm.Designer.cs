namespace Cinema_Assentos.Forms
{
    partial class ConsultasForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblPergunta;
        private System.Windows.Forms.ComboBox cmbPerguntas;
        private System.Windows.Forms.Label lblSessao;
        private System.Windows.Forms.ComboBox cmbSessao;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Button btnFechar;
        private System.Windows.Forms.TextBox txtSql;
        private System.Windows.Forms.DataGridView dgvResultado;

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
            this.lblPergunta = new System.Windows.Forms.Label();
            this.cmbPerguntas = new System.Windows.Forms.ComboBox();
            this.lblSessao = new System.Windows.Forms.Label();
            this.cmbSessao = new System.Windows.Forms.ComboBox();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnPdf = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            this.txtSql = new System.Windows.Forms.TextBox();
            this.dgvResultado = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultado)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPergunta
            // 
            this.lblPergunta.AutoSize = true;
            this.lblPergunta.Location = new System.Drawing.Point(15, 18);
            this.lblPergunta.Name = "lblPergunta";
            this.lblPergunta.Size = new System.Drawing.Size(63, 17);
            this.lblPergunta.TabIndex = 0;
            this.lblPergunta.Text = "Pergunta:";
            // 
            // cmbPerguntas
            // 
            this.cmbPerguntas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPerguntas.FormattingEnabled = true;
            this.cmbPerguntas.Location = new System.Drawing.Point(80, 15);
            this.cmbPerguntas.Name = "cmbPerguntas";
            this.cmbPerguntas.Size = new System.Drawing.Size(620, 25);
            this.cmbPerguntas.TabIndex = 1;
            this.cmbPerguntas.SelectedIndexChanged += new System.EventHandler(this.CmbPerguntas_SelectedIndexChanged);
            // 
            // lblSessao
            // 
            this.lblSessao.AutoSize = true;
            this.lblSessao.Location = new System.Drawing.Point(715, 18);
            this.lblSessao.Name = "lblSessao";
            this.lblSessao.Size = new System.Drawing.Size(52, 17);
            this.lblSessao.TabIndex = 2;
            this.lblSessao.Text = "Sessão:";
            this.lblSessao.Visible = false;
            // 
            // cmbSessao
            // 
            this.cmbSessao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSessao.FormattingEnabled = true;
            this.cmbSessao.Location = new System.Drawing.Point(765, 15);
            this.cmbSessao.Name = "cmbSessao";
            this.cmbSessao.Size = new System.Drawing.Size(220, 25);
            this.cmbSessao.TabIndex = 3;
            this.cmbSessao.Visible = false;
            this.cmbSessao.SelectedIndexChanged += new System.EventHandler(this.CmbSessao_SelectedIndexChanged);
            // 
            // btnExcel
            // 
            this.btnExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(115)))), ((int)(((byte)(70)))));
            this.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcel.ForeColor = System.Drawing.Color.White;
            this.btnExcel.Location = new System.Drawing.Point(15, 50);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(130, 32);
            this.btnExcel.TabIndex = 5;
            this.btnExcel.Text = "Exportar Excel";
            this.btnExcel.UseVisualStyleBackColor = false;
            this.btnExcel.Click += new System.EventHandler(this.BtnExcel_Click);
            // 
            // btnPdf
            // 
            this.btnPdf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPdf.ForeColor = System.Drawing.Color.White;
            this.btnPdf.Location = new System.Drawing.Point(151, 50);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(130, 32);
            this.btnPdf.TabIndex = 6;
            this.btnPdf.Text = "Exportar PDF";
            this.btnPdf.UseVisualStyleBackColor = false;
            this.btnPdf.Click += new System.EventHandler(this.BtnPdf_Click);
            // 
            // btnFechar
            // 
            this.btnFechar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFechar.AutoSize = true;
            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFechar.ForeColor = System.Drawing.Color.White;
            this.btnFechar.Location = new System.Drawing.Point(934, 50);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(75, 32);
            this.btnFechar.TabIndex = 7;
            this.btnFechar.Text = "Voltar";
            this.btnFechar.UseVisualStyleBackColor = false;
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);
            // 
            // txtSql
            // 
            this.txtSql.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSql.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtSql.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtSql.Location = new System.Drawing.Point(15, 92);
            this.txtSql.Multiline = true;
            this.txtSql.Name = "txtSql";
            this.txtSql.ReadOnly = true;
            this.txtSql.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSql.Size = new System.Drawing.Size(994, 145);
            this.txtSql.TabIndex = 7;
            // 
            // dgvResultado
            // 
            this.dgvResultado.AllowUserToAddRows = false;
            this.dgvResultado.AllowUserToDeleteRows = false;
            this.dgvResultado.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvResultado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResultado.BackgroundColor = System.Drawing.Color.White;
            this.dgvResultado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResultado.Location = new System.Drawing.Point(15, 250);
            this.dgvResultado.Name = "dgvResultado";
            this.dgvResultado.ReadOnly = true;
            this.dgvResultado.RowHeadersVisible = false;
            this.dgvResultado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResultado.Size = new System.Drawing.Size(994, 370);
            this.dgvResultado.TabIndex = 8;
            // 
            // ConsultasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 640);
            this.Controls.Add(this.dgvResultado);
            this.Controls.Add(this.txtSql);
            this.Controls.Add(this.btnFechar);
            this.Controls.Add(this.btnPdf);
            this.Controls.Add(this.btnExcel);
            this.Controls.Add(this.cmbSessao);
            this.Controls.Add(this.lblSessao);
            this.Controls.Add(this.cmbPerguntas);
            this.Controls.Add(this.lblPergunta);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "ConsultasForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Consultas SQL - Cinema IFSP";
            this.Load += new System.EventHandler(this.ConsultasForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}