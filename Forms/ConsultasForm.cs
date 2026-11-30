using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Cinema_Assentos.Data;
using Cinema_Assentos.Utils;
using MySqlConnector;

namespace Cinema_Assentos.Forms
{
    public partial class ConsultasForm : Form
    {
        private readonly List<ConsultaItem> _consultas = new List<ConsultaItem>();

        public ConsultasForm()
        {
            InitializeComponent();
            dgvResultado.CellFormatting += DgvResultado_CellFormatting;
        }

        private void ConsultasForm_Load(object sender, EventArgs e)
        {
            // Protege o Designer visual de tentar conectar no MySQL durante a edição
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            CarregarSessoes();
            CarregarPerguntas();
        }

        private void CarregarSessoes()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecutarConsulta(
                    @"SELECT s.id_sessao, CONCAT('Sessão #', s.id_sessao, ' - ', f.titulo, ' (Sala ', s.numero_sala, ')') AS descricao
                      FROM sessao s
                      JOIN filme f ON f.id_filme = s.id_filme
                      ORDER BY s.id_sessao;");

                cmbSessao.DisplayMember = "descricao";
                cmbSessao.ValueMember = "id_sessao";
                cmbSessao.DataSource = dt;
            }
            catch
            {
                // Mantém combo vazio caso ainda não haja conexão
            }
        }

        private void CarregarPerguntas()
        {
            _consultas.Clear();

            _consultas.Add(new ConsultaItem(
                "1. Qual o mapa de ocupação de uma sessão, assento a assento?",
                @"SELECT a.numero_sala, a.fileira, a.numero, a.tipo_assento, 
       IF(i.id_ingresso IS NOT NULL, 'Ocupado', 'Disponível') AS status_assento
FROM assento a
JOIN sessao s ON s.numero_sala = a.numero_sala
LEFT JOIN ingresso i ON i.id_sessao = s.id_sessao 
    AND i.sala_assento = a.numero_sala 
    AND i.fileira_assento = a.fileira 
    AND i.numero_assento = a.numero
WHERE s.id_sessao = @id_sessao;", true));

            _consultas.Add(new ConsultaItem(
                "2. Qual o faturamento por filme e por sala no mês?",
                @"SELECT f.titulo, s.numero_sala, SUM(i.preco_praticado) AS faturamento_total
FROM ingresso i
JOIN sessao s ON i.id_sessao = s.id_sessao
JOIN filme f ON s.id_filme = f.id_filme
WHERE MONTH(i.data_hora_venda) = 11 AND YEAR(i.data_hora_venda) = 2026
GROUP BY f.id_filme, f.titulo, s.numero_sala;"));

            _consultas.Add(new ConsultaItem(
                "3. Quais sessões ficaram abaixo de 30% de ocupação?",
                @"SELECT s.id_sessao, f.titulo, s.numero_sala, sa.capacidade_total,
       COUNT(i.id_ingresso) AS total_vendidos,
       ROUND((COUNT(i.id_ingresso) * 100.0) / NULLIF(sa.capacidade_total, 0), 2) AS taxa_ocupacao_pct
FROM sessao s
JOIN filme f ON s.id_filme = f.id_filme
JOIN sala sa ON s.numero_sala = sa.numero_sala
LEFT JOIN ingresso i ON s.id_sessao = i.id_sessao
GROUP BY s.id_sessao, f.titulo, s.numero_sala, sa.capacidade_total
HAVING taxa_ocupacao_pct < 30.00;"));

            _consultas.Add(new ConsultaItem(
                "4. Quais assentos são os mais vendidos de cada sala?",
                @"SELECT a.numero_sala, a.fileira, a.numero, COUNT(i.id_ingresso) AS total_vendas
FROM assento a
JOIN ingresso i ON i.sala_assento = a.numero_sala 
    AND i.fileira_assento = a.fileira 
    AND i.numero_assento = a.numero
GROUP BY a.numero_sala, a.fileira, a.numero
ORDER BY a.numero_sala, total_vendas DESC;"));

            _consultas.Add(new ConsultaItem(
                "5. Qual o percentual de meia-entrada por filme?",
                @"SELECT f.titulo,
       COUNT(i.id_ingresso) AS total_ingressos,
       COUNT(CASE WHEN cd.percentual_desconto = 50.00 THEN i.id_ingresso END) AS qtd_meia_entrada,
       ROUND(IFNULL((COUNT(CASE WHEN cd.percentual_desconto = 50.00 THEN i.id_ingresso END) * 100.0) / NULLIF(COUNT(i.id_ingresso), 0), 0), 2) AS percentual_meia_entrada
FROM filme f
LEFT JOIN sessao s ON f.id_filme = s.id_filme
LEFT JOIN ingresso i ON s.id_sessao = i.id_sessao
LEFT JOIN categoria_desconto cd ON i.id_categoria = cd.id_categoria
GROUP BY f.id_filme, f.titulo;"));

            _consultas.Add(new ConsultaItem(
                "6. Qual o cliente que realizou o maior número de compras de ingressos no período?",
                @"SELECT c.nome, c.cpf, COUNT(i.id_ingresso) AS total_ingressos_comprados
FROM cliente c
JOIN ingresso i ON c.id_cliente = i.id_cliente
GROUP BY c.id_cliente, c.nome, c.cpf
ORDER BY total_ingressos_comprados DESC
LIMIT 1;"));

            _consultas.Add(new ConsultaItem(
                "7. Qual a categoria de desconto mais utilizada pelos clientes?",
                @"SELECT cd.descricao AS categoria_desconto, COUNT(i.id_ingresso) AS qtd_utilizada
FROM categoria_desconto cd
JOIN ingresso i ON cd.id_categoria = i.id_categoria
GROUP BY cd.id_categoria, cd.descricao
ORDER BY qtd_utilizada DESC;"));

            _consultas.Add(new ConsultaItem(
                "8. Qual o total de valor reembolsado por motivo de cancelamento?",
                @"SELECT c.motivo, COUNT(c.id_cancelamento) AS qtd_cancelamentos, SUM(c.valor_reembolsado) AS total_reembolsado
FROM cancelamento c
GROUP BY c.motivo;"));

            _consultas.Add(new ConsultaItem(
                "9. Quais filmes tiveram faturamento total superior a R$ 50,00?",
                @"SELECT f.titulo, SUM(i.preco_praticado) AS faturamento
FROM filme f
JOIN sessao s ON f.id_filme = s.id_filme
JOIN ingresso i ON s.id_sessao = i.id_sessao
GROUP BY f.id_filme, f.titulo
HAVING faturamento > 50.00;"));

            _consultas.Add(new ConsultaItem(
                "10. Qual a média de preço praticado dos ingressos por gênero de filme?",
                @"SELECT f.genero, ROUND(AVG(i.preco_praticado), 2) AS media_preco
FROM filme f
JOIN sessao s ON f.id_filme = s.id_filme
JOIN ingresso i ON s.id_sessao = i.id_sessao
GROUP BY f.genero;"));

            cmbPerguntas.DisplayMember = "Titulo";
            cmbPerguntas.DataSource = _consultas;
        }

        private void CmbPerguntas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cmbPerguntas.SelectedItem is ConsultaItem item))
                return;

            lblSessao.Visible = item.UsaParametroSessao;
            cmbSessao.Visible = item.UsaParametroSessao;

            txtSql.Text = $"-- {item.Titulo}{Environment.NewLine}{item.Sql}";
            ExecutarConsultaSelecionada();
        }

        private void CmbSessao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPerguntas.SelectedItem is ConsultaItem item && item.UsaParametroSessao)
            {
                ExecutarConsultaSelecionada();
            }
        }

        private void ExecutarConsultaSelecionada()
        {
            if (!(cmbPerguntas.SelectedItem is ConsultaItem item))
                return;

            try
            {
                DataTable dt;
                if (item.UsaParametroSessao)
                {
                    int idSessao = cmbSessao.SelectedValue != null ? Convert.ToInt32(cmbSessao.SelectedValue) : 1;
                    dt = DatabaseHelper.ExecutarConsulta(item.Sql, new MySqlParameter("@id_sessao", idSessao));
                }
                else
                {
                    dt = DatabaseHelper.ExecutarConsulta(item.Sql);
                }

                dgvResultado.DataSource = dt;
                FormatarColunasResultado();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao executar consulta: {ex.Message}", "Erro SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatarColunasResultado()
        {
            CultureInfo culturaBrasileira = CultureInfo.GetCultureInfo("pt-BR");

            foreach (DataGridViewColumn coluna in dgvResultado.Columns)
            {
                string nomeColuna = (coluna.Name + " " + coluna.DataPropertyName).ToLowerInvariant();

                if (nomeColuna.Contains("faturamento") ||
                    nomeColuna.Contains("preco") ||
                    nomeColuna.Contains("reembolsado") ||
                    nomeColuna.Contains("valor"))
                {
                    coluna.DefaultCellStyle.Format = "C2";
                    coluna.DefaultCellStyle.FormatProvider = culturaBrasileira;
                }
                else if (nomeColuna.Contains("percentual") || nomeColuna.Contains("_pct"))
                {
                    coluna.DefaultCellStyle.Format = "N2";
                    coluna.DefaultCellStyle.FormatProvider = culturaBrasileira;
                }
            }
        }

        private void DgvResultado_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null || e.Value == DBNull.Value)
                return;

            DataGridViewColumn coluna = dgvResultado.Columns[e.ColumnIndex];
            string nomeColuna = (coluna.Name + " " + coluna.DataPropertyName).ToLowerInvariant();

            if (nomeColuna.Contains("percentual") || nomeColuna.Contains("_pct"))
            {
                decimal percentual;
                if (decimal.TryParse(Convert.ToString(e.Value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out percentual))
                {
                    e.Value = percentual.ToString("N2", CultureInfo.GetCultureInfo("pt-BR")) + "%";
                    e.FormattingApplied = true;
                }
            }
        }

        private void BtnExcel_Click(object sender, EventArgs e)
        {
            if (cmbPerguntas.SelectedItem is ConsultaItem item)
            {
                ExportadorRelatorios.ExportarCsv(dgvResultado, "consulta_cinema");
            }
        }

        private void BtnPdf_Click(object sender, EventArgs e)
        {
            if (cmbPerguntas.SelectedItem is ConsultaItem item)
            {
                ExportadorRelatorios.ExportarPdf(dgvResultado, item.Titulo);
            }
        }

        private void BtnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private class ConsultaItem
        {
            public string Titulo { get; }
            public string Sql { get; }
            public bool UsaParametroSessao { get; }

            public ConsultaItem(string titulo, string sql, bool usaParametroSessao = false)
            {
                Titulo = titulo;
                Sql = sql;
                UsaParametroSessao = usaParametroSessao;
            }

            public override string ToString() => Titulo;
        }
    }
}