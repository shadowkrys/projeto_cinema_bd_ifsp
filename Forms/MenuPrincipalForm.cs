using System;
using System.Windows.Forms;
using Cinema_Assentos.Data;

namespace Cinema_Assentos.Forms
{
    public partial class MenuPrincipalForm : Form
    {
        public MenuPrincipalForm()
        {
            InitializeComponent();
            BuildMenu();
        }
        private void BuildMenu()
        {
            var cadastros = new ToolStripMenuItem("Cadastros");
            foreach (var table in CrudForm.Tables) { var item = new ToolStripMenuItem(table.Title); item.Click += (s, e) => new CrudForm(table).ShowDialog(this); cadastros.DropDownItems.Add(item); }
            var consultas = new ToolStripMenuItem("Consultas SQL"); consultas.Click += (s, e) => new ConsultasForm().ShowDialog(this);
            var testar = new ToolStripMenuItem("Testar conexão"); testar.Click += (s, e) => { string message; var ok = DatabaseHelper.TestarConexao(out message); MessageBox.Show(message, "MySQL", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning); };
            menuPrincipal.Items.Add(cadastros); menuPrincipal.Items.Add(consultas); menuPrincipal.Items.Add(testar);
        }

    }
}
