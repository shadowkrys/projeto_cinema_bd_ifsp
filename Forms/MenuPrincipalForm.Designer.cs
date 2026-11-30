using System.Drawing;
using System.Windows.Forms;

namespace Cinema_Assentos.Forms
{
    partial class MenuPrincipalForm
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuPrincipal;
        private Label tituloLabel;
        private Label descricaoLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuPrincipal = new System.Windows.Forms.MenuStrip();
            this.tituloLabel = new System.Windows.Forms.Label();
            this.descricaoLabel = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SuspendLayout();
            // 
            // menuPrincipal
            // 
            this.menuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.menuPrincipal.Name = "menuPrincipal";
            this.menuPrincipal.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuPrincipal.Size = new System.Drawing.Size(771, 24);
            this.menuPrincipal.TabIndex = 2;
            // 
            // tituloLabel
            // 
            this.tituloLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.tituloLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.tituloLabel.Location = new System.Drawing.Point(0, 24);
            this.tituloLabel.Name = "tituloLabel";
            this.tituloLabel.Size = new System.Drawing.Size(771, 87);
            this.tituloLabel.TabIndex = 1;
            this.tituloLabel.Text = "Sistema de Cinema IFSP";
            this.tituloLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // descricaoLabel
            // 
            this.descricaoLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.descricaoLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.descricaoLabel.Location = new System.Drawing.Point(0, 111);
            this.descricaoLabel.Name = "descricaoLabel";
            this.descricaoLabel.Size = new System.Drawing.Size(771, 48);
            this.descricaoLabel.TabIndex = 0;
            this.descricaoLabel.Text = "Use o menu para gerenciar filmes, salas, assentos, clientes, sessões, ingressos e" +
    " relatórios.";
            this.descricaoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // MenuPrincipalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(771, 172);
            this.Controls.Add(this.descricaoLabel);
            this.Controls.Add(this.tituloLabel);
            this.Controls.Add(this.menuPrincipal);
            this.MainMenuStrip = this.menuPrincipal;
            this.Name = "MenuPrincipalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cinema IFSP - Sistema de gestão";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private ContextMenuStrip contextMenuStrip1;
    }
}