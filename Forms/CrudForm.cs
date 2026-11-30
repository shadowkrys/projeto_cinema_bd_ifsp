using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Cinema_Assentos.Data;
using Cinema_Assentos.Utils;
using MySqlConnector;

namespace Cinema_Assentos.Forms
{
    [DesignerCategory("Form")]
    public partial class CrudForm : Form
    {
        private TableSpec spec;
        private readonly Dictionary<string, Control> inputs = new Dictionary<string, Control>();
        private DataRow editingRow;

        public CrudForm()
        {
            InitializeComponent();
            fecharButton.Visible = true;
            fecharButton.BringToFront();
            grid.CellFormatting += GridCellFormatting;
        }

        public CrudForm(TableSpec table) : this()
        {
            spec = table;
            Text = "Cadastro de " + table.Title;
            Load += (s, e) => LoadData();
            Build();
        }

        private void Build()
        {
            if (spec == null) return;

            foreach (var field in spec.Fields.Where(f => !f.Auto))
            {
                var panel = new Panel { Width = 180, Height = 88 };
                panel.Controls.Add(new Label { Text = field.Label, Dock = DockStyle.Top, Height = 22 });
                Control input = CreateInput(field);
                input.Dock = DockStyle.Top;
                panel.Controls.Add(input);
                editor.Controls.Add(panel);
                inputs[field.Name] = input;
            }
            grid.CellDoubleClick += GridCellDoubleClick;
        }

        private Button Button(string text, EventHandler click)
        {
            var b = new Button { Text = text, AutoSize = true };
            b.Click += click;
            return b;
        }

        private Control CreateInput(FieldSpec field)
        {
            if (field.ReferenceSql != null)
            {
                var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Texto", ValueMember = "Valor" };
                try
                {
                    var data = DatabaseHelper.ExecutarConsulta(field.ReferenceSql);
                    var list = new List<ComboItem>();
                    foreach (DataRow row in data.Rows)
                        list.Add(new ComboItem(row[0], row[1].ToString()));
                    combo.DataSource = list;
                }
                catch { }
                return combo;
            }
            if (field.Name.IndexOf("data", StringComparison.OrdinalIgnoreCase) >= 0)
                return new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm:ss", ShowUpDown = true, Value = DateTime.Now };

            var textBox = new TextBox();
            if (field.Name.Equals("cpf", StringComparison.OrdinalIgnoreCase))
            {
                return new MaskedTextBox
                {
                    Mask = "000.000.000-00",
                    PromptChar = '_',
                    HidePromptOnLeave = false,
                    BeepOnError = true,
                    Tag = field.Name
                };
            }
            else if (field.Name.Equals("telefone", StringComparison.OrdinalIgnoreCase))
            {
                return new MaskedTextBox
                {
                    Mask = "(00) 00000-0000",
                    PromptChar = '_',
                    HidePromptOnLeave = false,
                    BeepOnError = true,
                    Tag = field.Name
                };
            }
            else if (EhCampoInteiro(field.Name))
            {
                textBox.KeyPress += ApenasNumeros;
            }
            else if (EhCampoDecimal(field.Name))
            {
                textBox.KeyPress += ApenasNumeroDecimal;
            }

            return textBox;
        }

        private static bool EhCampoInteiro(string nome)
        {
            return nome.StartsWith("id_", StringComparison.OrdinalIgnoreCase)
                || nome.StartsWith("numero", StringComparison.OrdinalIgnoreCase)
                || nome.IndexOf("duracao", StringComparison.OrdinalIgnoreCase) >= 0
                || nome.IndexOf("capacidade", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool EhCampoDecimal(string nome)
        {
            return nome.IndexOf("preco", StringComparison.OrdinalIgnoreCase) >= 0
                || nome.IndexOf("valor", StringComparison.OrdinalIgnoreCase) >= 0
                || nome.IndexOf("percentual", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void ApenasNumeros(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private static void ApenasNumeroDecimal(object sender, KeyPressEventArgs e)
        {
            var textBox = (TextBox)sender;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
                e.Handled = true;
            else if ((e.KeyChar == ',' || e.KeyChar == '.') && (textBox.Text.Contains(",") || textBox.Text.Contains(".")))
                e.Handled = true;
        }

        private static void AplicarMascaraCpf(TextBox textBox)
        {
            string numeros = SomenteNumeros(textBox.Text);
            if (numeros.Length != 11) return;
            textBox.Text = Convert.ToInt64(numeros).ToString("000\\.000\\.000-00");
        }

        private static void AplicarMascaraTelefone(TextBox textBox)
        {
            string numeros = SomenteNumeros(textBox.Text);
            if (numeros.Length == 10)
                textBox.Text = Convert.ToInt64(numeros).ToString("(00) 0000-0000");
            else if (numeros.Length == 11)
                textBox.Text = Convert.ToInt64(numeros).ToString("(00) 00000-0000");
        }

        private static string SomenteNumeros(string valor)
        {
            var numeros = new System.Text.StringBuilder();
            foreach (char caractere in valor ?? "")
                if (char.IsDigit(caractere)) numeros.Append(caractere);
            return numeros.ToString();
        }

        private void LoadData()
        {
            if (spec == null) return;
            try
            {
                string sql = spec.Table == "telefone_cliente"
                    ? "SELECT tc.id_cliente, c.nome AS nome_cliente, tc.telefone FROM telefone_cliente tc JOIN cliente c ON c.id_cliente = tc.id_cliente ORDER BY c.nome, tc.telefone"
                    : "SELECT * FROM `" + spec.Table + "`";
                grid.DataSource = DatabaseHelper.ExecutarConsulta(sql);
                FormatarColunas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormatarColunas()
        {
            var cultura = CultureInfo.GetCultureInfo("pt-BR");
            foreach (DataGridViewColumn coluna in grid.Columns)
            {
                string nome = (coluna.Name + " " + coluna.DataPropertyName).ToLowerInvariant();
                if (nome.Contains("preco") || nome.Contains("valor"))
                {
                    coluna.DefaultCellStyle.Format = "C2";
                    coluna.DefaultCellStyle.FormatProvider = cultura;
                }
            }
        }

        private void GridCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null || e.Value == DBNull.Value)
                return;

            DataGridViewColumn coluna = grid.Columns[e.ColumnIndex];
            string nome = (coluna.Name + " " + coluna.DataPropertyName).ToLowerInvariant();
            if (!nome.Contains("percentual"))
                return;

            decimal percentual;
            if (decimal.TryParse(Convert.ToString(e.Value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out percentual))
            {
                e.Value = percentual.ToString("N2", CultureInfo.GetCultureInfo("pt-BR")) + "%";
                e.FormattingApplied = true;
            }
        }

        private void GridCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            editingRow = ((DataRowView)grid.Rows[e.RowIndex].DataBoundItem).Row;
            foreach (var f in spec.Fields.Where(x => !x.Auto))
                SetControlValue(inputs[f.Name], editingRow[f.Name]);
        }

        private void SetControlValue(Control c, object value)
        {
            var combo = c as ComboBox;
            if (combo != null) combo.SelectedValue = value;
            else if (c is MaskedTextBox)
            {
                var masked = (MaskedTextBox)c;
                string numeros = SomenteNumeros(value == DBNull.Value ? "" : Convert.ToString(value));
                if (masked.Tag != null && masked.Tag.ToString().Equals("telefone", StringComparison.OrdinalIgnoreCase) && numeros.Length == 10)
                    masked.Mask = "(00) 0000-0000";
                masked.Text = numeros;
            }
            else if (c is DateTimePicker) ((DateTimePicker)c).Value = Convert.ToDateTime(value);
            else c.Text = value == DBNull.Value ? "" : Convert.ToString(value);
        }

        private object Value(FieldSpec f)
        {
            var c = inputs[f.Name];
            var combo = c as ComboBox;
            if (combo != null) return combo.SelectedValue ?? DBNull.Value;
            var masked = c as MaskedTextBox;
            if (masked != null)
            {
                if (!masked.MaskCompleted)
                    throw new ApplicationException("Preencha corretamente o campo " + f.Label + ".");
                return masked.Text;
            }
            if (c is DateTimePicker) return ((DateTimePicker)c).Value;
            if (string.IsNullOrWhiteSpace(c.Text) && f.Nullable) return DBNull.Value;
            if (string.IsNullOrWhiteSpace(c.Text)) throw new ApplicationException("Preencha o campo " + f.Label + ".");
            return ConvertValue(c.Text, f.Name);
        }

        private object ConvertValue(string text, string name)
        {
            if (name.IndexOf("preco", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("valor", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("percentual", StringComparison.OrdinalIgnoreCase) >= 0)
                return decimal.Parse(text);
            if (name.StartsWith("id_") || name.StartsWith("numero") || name.IndexOf("duracao", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("capacidade", StringComparison.OrdinalIgnoreCase) >= 0)
                return int.Parse(text);
            return text;
        }

        private void Save(object sender, EventArgs e)
        {
            try
            {
                var fields = spec.Fields.Where(f => !f.Auto).ToList();
                var parameters = fields.Select(f => DatabaseHelper.Parametro("@" + f.Name, Value(f))).ToArray();
                string sql;
                if (editingRow == null)
                    sql = "INSERT INTO `" + spec.Table + "` (" + string.Join(",", fields.Select(f => "`" + f.Name + "`")) + ") VALUES (" + string.Join(",", fields.Select(f => "@" + f.Name)) + ")";
                else
                {
                    var keys = spec.Fields.Where(f => f.Key).ToList();
                    sql = "UPDATE `" + spec.Table + "` SET " + string.Join(",", fields.Where(f => !f.Key).Select(f => "`" + f.Name + "`=@" + f.Name)) + " WHERE " + string.Join(" AND ", keys.Select(f => "`" + f.Name + "`=@old_" + f.Name));
                    foreach (var key in keys)
                        parameters = parameters.Concat(new[] { DatabaseHelper.Parametro("@old_" + key.Name, editingRow[key.Name]) }).ToArray();
                }
                DatabaseHelper.ExecutarComando(sql, parameters);
                MessageBox.Show("Registro salvo.");
                ClearEditor();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Delete(object sender, EventArgs e)
        {
            if (editingRow == null)
            {
                MessageBox.Show("Selecione um registro com duplo clique.");
                return;
            }
            if (MessageBox.Show("Excluir o registro selecionado?", "Confirmação", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                var keys = spec.Fields.Where(f => f.Key).Select(f => DatabaseHelper.Parametro("@" + f.Name, editingRow[f.Name])).ToArray();
                DatabaseHelper.ExecutarComando("DELETE FROM `" + spec.Table + "` WHERE " + string.Join(" AND ", spec.Fields.Where(f => f.Key).Select(f => "`" + f.Name + "`=@" + f.Name)), keys);
                ClearEditor();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearEditor()
        {
            editingRow = null;
            foreach (var c in inputs.Values)
            {
                if (c is ComboBox) ((ComboBox)c).SelectedIndex = -1;
                else if (c is DateTimePicker) ((DateTimePicker)c).Value = DateTime.Now;
                else if (c is MaskedTextBox)
                {
                    var masked = (MaskedTextBox)c;
                    if (masked.Tag != null && masked.Tag.ToString().Equals("telefone", StringComparison.OrdinalIgnoreCase))
                        masked.Mask = "(00) 00000-0000";
                    masked.Text = "";
                }
                else c.Text = "";
            }
        }

        private void LimparClick(object sender, EventArgs e)
        {
            ClearEditor();
        }

        private void ExportarExcelClick(object sender, EventArgs e)
        {
            string titulo = spec != null ? spec.Title : "Relatorio";
            ExportadorRelatorios.ExportarCsv(grid, titulo);
        }

        private void ExportarPdfClick(object sender, EventArgs e)
        {
            string titulo = spec != null ? spec.Title : "Relatorio";
            ExportadorRelatorios.ExportarPdf(grid, titulo);
        }

        private void FecharClick(object sender, EventArgs e)
        {
            Close();
        }

        private class ComboItem
        {
            public object Valor { get; private set; }
            public string Texto { get; private set; }
            public ComboItem(object value, string text) { Valor = value; Texto = text; }
        }

        public static TableSpec[] Tables =
        {
            new TableSpec("filme", "Filmes", new FieldSpec("id_filme", "Código", true, true), new FieldSpec("titulo", "Título"), new FieldSpec("genero", "Gênero"), new FieldSpec("duracao_min", "Duração (min)"), new FieldSpec("classificacao_etaria", "Classificação")),
            new TableSpec("sala", "Salas", new FieldSpec("numero_sala", "Número", true), new FieldSpec("capacidade_total", "Capacidade"), new FieldSpec("tipo_tecnologia", "Tecnologia")),
            new TableSpec("assento", "Assentos", new FieldSpec("numero_sala", "Sala", true, false, false, "SELECT numero_sala, CONCAT('Sala ',numero_sala) FROM sala ORDER BY numero_sala"), new FieldSpec("fileira", "Fileira", true), new FieldSpec("numero", "Número", true), new FieldSpec("tipo_assento", "Tipo")),
            new TableSpec("cliente", "Clientes", new FieldSpec("id_cliente", "Código", true, true), new FieldSpec("nome", "Nome"), new FieldSpec("cpf", "CPF"), new FieldSpec("email", "E-mail", false, false, true)),
            new TableSpec("telefone_cliente", "Telefones", new FieldSpec("id_cliente", "Cliente", true, false, false, "SELECT id_cliente, CONCAT(nome, ' (ID: ', id_cliente, ')') AS nome_cliente FROM cliente ORDER BY nome"), new FieldSpec("telefone", "Telefone", true)),
            new TableSpec("categoria_desconto", "Categorias de desconto", new FieldSpec("id_categoria", "Código", true, true), new FieldSpec("descricao", "Descrição"), new FieldSpec("percentual_desconto", "Percentual")),
            new TableSpec("forma_pagamento", "Formas de pagamento", new FieldSpec("id_pagamento", "Código", true, true), new FieldSpec("descricao", "Descrição")),
            new TableSpec("sessao", "Sessões", new FieldSpec("id_sessao", "Código", true, true), new FieldSpec("data_hora", "Data e hora"), new FieldSpec("idioma_audio", "Idioma/áudio"), new FieldSpec("preco_base", "Preço base"), new FieldSpec("id_filme", "Filme", false, false, false, "SELECT id_filme, titulo FROM filme ORDER BY titulo"), new FieldSpec("numero_sala", "Sala", false, false, false, "SELECT numero_sala, CONCAT('Sala ',numero_sala) FROM sala ORDER BY numero_sala")),
            new TableSpec("ingresso", "Ingressos", new FieldSpec("id_ingresso", "Código", true, true), new FieldSpec("preco_praticado", "Preço"), new FieldSpec("canal_venda", "Canal"), new FieldSpec("data_hora_venda", "Data e hora"), new FieldSpec("id_sessao", "Sessão", false, false, false, "SELECT id_sessao, CONCAT('Sessão ',id_sessao,' - ',DATE_FORMAT(data_hora,'%d/%m/%Y %H:%i')) FROM sessao ORDER BY id_sessao"), new FieldSpec("sala_assento", "Sala do assento", false, false, false, "SELECT DISTINCT numero_sala, CONCAT('Sala ',numero_sala) FROM assento ORDER BY numero_sala"), new FieldSpec("fileira_assento", "Fileira"), new FieldSpec("numero_assento", "Número"), new FieldSpec("id_cliente", "Cliente", false, false, false, "SELECT id_cliente, CONCAT(nome, ' (ID: ', id_cliente, ')') FROM cliente ORDER BY nome"), new FieldSpec("id_categoria", "Categoria", false, false, false, "SELECT id_categoria, CONCAT(descricao, ' (ID: ', id_categoria, ')') FROM categoria_desconto ORDER BY descricao"), new FieldSpec("id_pagamento", "Pagamento", false, false, false, "SELECT id_pagamento, CONCAT(descricao, ' (ID: ', id_pagamento, ')') FROM forma_pagamento ORDER BY descricao")),
            new TableSpec("cancelamento", "Cancelamentos", new FieldSpec("id_cancelamento", "Código", true, true), new FieldSpec("data_hora_cancelamento", "Data e hora"), new FieldSpec("motivo", "Motivo"), new FieldSpec("valor_reembolsado", "Valor reembolsado"), new FieldSpec("id_ingresso", "Ingresso", false, false, false, "SELECT id_ingresso, CONCAT('Ingresso ',id_ingresso) FROM ingresso ORDER BY id_ingresso"))
        };

        private void barraAcoes_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    public class FieldSpec
    {
        public string Name;
        public string Label;
        public bool Key;
        public bool Auto;
        public bool Nullable;
        public string ReferenceSql;

        public FieldSpec(string name, string label, bool key = false, bool auto = false, bool nullable = false, string referenceSql = null)
        {
            Name = name;
            Label = label;
            Key = key;
            Auto = auto;
            Nullable = nullable;
            ReferenceSql = referenceSql;
        }
    }

    public class TableSpec
    {
        public string Table;
        public string Title;
        public FieldSpec[] Fields;

        public TableSpec(string table, string title, params FieldSpec[] fields)
        {
            Table = table;
            Title = title;
            Fields = fields;
        }
    }
}