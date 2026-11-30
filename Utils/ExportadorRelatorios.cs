using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cinema_Assentos.Utils
{
    public static class ExportadorRelatorios
    {
        public static void ExportarCsv(DataGridView grid, string titulo)
        {
            using (var dialog = new SaveFileDialog { Filter = "CSV do Excel (*.csv)|*.csv", FileName = Sanitize(titulo) + ".csv" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                using (var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                {
                    writer.WriteLine(string.Join(";", grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Select(c => Quote(c.HeaderText))));
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow) continue;
                        writer.WriteLine(string.Join(";", grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Select(c => Quote(row.Cells[c.Index].Value == null ? "" : row.Cells[c.Index].Value.ToString()))));
                    }
                }
            }
        }

        public static void ExportarPdf(DataGridView grid, string titulo)
        {
            using (var dialog = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = Sanitize(titulo) + ".pdf" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                var lines = new List<string> { titulo, "Emitido em: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") };
                lines.Add(string.Join(" | ", grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Select(c => c.HeaderText)));
                foreach (DataGridViewRow row in grid.Rows)
                    if (!row.IsNewRow) lines.Add(string.Join(" | ", grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Select(c => row.Cells[c.Index].Value == null ? "" : row.Cells[c.Index].Value.ToString())));
                WriteSimplePdf(dialog.FileName, lines);
            }
        }

        private static void WriteSimplePdf(string path, IEnumerable<string> lines)
        {
            var content = new StringBuilder("BT /F1 8 Tf 36 806 Td ");
            foreach (var line in lines.Take(55)) content.Append("(" + Escape(line.Length > 150 ? line.Substring(0, 150) : line) + ") Tj 0 -14 Td ");
            content.Append("ET");
            var objects = new[] { "<< /Type /Catalog /Pages 2 0 R >>", "<< /Type /Pages /Kids [3 0 R] /Count 1 >>", "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>", "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>", "<< /Length " + Encoding.ASCII.GetByteCount(content.ToString()) + " >>\nstream\n" + content + "\nendstream" };
            using (var stream = new FileStream(path, FileMode.Create))
            using (var writer = new StreamWriter(stream, Encoding.ASCII))
            {
                writer.WriteLine("%PDF-1.4"); var offsets = new List<long> { 0 };
                for (var i = 0; i < objects.Length; i++) { writer.Flush(); offsets.Add(stream.Position); writer.WriteLine((i + 1) + " 0 obj"); writer.WriteLine(objects[i]); writer.WriteLine("endobj"); }
                writer.Flush(); var xref = stream.Position; writer.WriteLine("xref\n0 " + (objects.Length + 1)); writer.WriteLine("0000000000 65535 f ");
                for (var i = 1; i < offsets.Count; i++) writer.WriteLine(offsets[i].ToString("D10") + " 00000 n ");
                writer.WriteLine("trailer\n<< /Size " + (objects.Length + 1) + " /Root 1 0 R >>\nstartxref\n" + xref + "\n%%EOF");
            }
        }

        private static string Quote(string value) { return "\"" + (value ?? "").Replace("\"", "\"\"") + "\""; }
        private static string Escape(string value) { return (value ?? "").Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)").Replace("\r", " ").Replace("\n", " "); }
        private static string Sanitize(string value) { return string.Join("_", (value ?? "Relatorio").Split(Path.GetInvalidFileNameChars())); }
    }
}
