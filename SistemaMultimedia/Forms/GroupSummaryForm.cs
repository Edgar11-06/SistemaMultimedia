using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using SistemaMultimedia.Utilities;

namespace SistemaMultimedia.Forms
{
    public partial class GroupSummaryForm : Form
    {
        public string? SelectedCategory { get; private set; }
        private readonly Dictionary<string, DataTable> _groups;
        // lista resumen usada por la grilla y las gráficas (mantiene orden y valores ya calculados)
        private readonly List<CategorySummary> _summaryList;

        public GroupSummaryForm(Dictionary<string, DataTable> groups)
        {
            InitializeComponent();
            _groups = groups ?? new Dictionary<string, DataTable>();

            BackColor = Color.FromArgb(30, 30, 30);

            _summaryList = _groups.Select(kv =>
            {
                // kv.Key puede tener formato "ColA=valA | ColB=valB" o "(Todos)"
                string display;
                if (string.Equals(kv.Key, "(Todos)", StringComparison.OrdinalIgnoreCase))
                {
                    display = "(Todos)";
                }
                else
                {
                    // split robusto: acepta '|' con o sin espacios alrededor
                    var parts = Regex.Split(kv.Key ?? string.Empty, @"\s*\|\s*");
                    var vals = parts.Select(p =>
                    {
                        var t = p?.Trim() ?? string.Empty;
                        var idx = t.IndexOf('=');
                        // si existe '=', toma lo que está a la derecha; si no, toma la parte completa
                        return idx >= 0 ? t.Substring(idx + 1).Trim() : t;
                    });
                    display = string.Join(" | ", vals.Where(v => !string.IsNullOrEmpty(v)));
                }

                return new CategorySummary
                {
                    Key = kv.Key ?? string.Empty,
                    Categoria = display,
                    Cantidad = kv.Value.Rows.Count,
                    SumaValor = SumValorSafe(kv.Value),
                    PromedioPrecioUnitario = AverageSafe(kv.Value, "PrecioUnitario")
                };
            }).OrderByDescending(x => x.SumaValor).ToList();

            ddvSummary.AutoGenerateColumns = true;
            ddvSummary.DataSource = _summaryList;
            ddvSummary.ReadOnly = true;
            ddvSummary.AllowUserToAddRows = false;
            ddvSummary.AllowUserToDeleteRows = false;
            ddvSummary.BackgroundColor = Color.White;
            ddvSummary.ForeColor = Color.Black;
            ddvSummary.DefaultCellStyle.ForeColor = Color.Black;
            ddvSummary.DefaultCellStyle.BackColor = Color.White;
            ddvSummary.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            ddvSummary.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            ddvSummary.RowHeadersDefaultCellStyle.ForeColor = Color.Black;
            ddvSummary.RowHeadersDefaultCellStyle.BackColor = Color.White;

            // asegurar que la columna Key no sea visible y ajustar encabezados una vez vinculada la data
            ddvSummary.DataBindingComplete += (s, e) =>
            {
                if (ddvSummary.Columns.Contains("Key"))
                    ddvSummary.Columns["Key"].Visible = false;
                if (ddvSummary.Columns.Contains("Categoria"))
                {
                    ddvSummary.Columns["Categoria"].HeaderText = "Categoria";
                    ddvSummary.Columns["Categoria"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            };

            ddvSummary.DoubleClick += (s, e) => SelectCurrentAndClose();
            btnCerrar.Click += (s, e) => Close();
            btnMostrarTodos.Click += (s, e) =>
            {
                SelectedCategory = null;
                DialogResult = DialogResult.OK;
                Close();
            };
        }

        private static decimal SumValorSafe(DataTable dt)
        {
            if (dt == null) return 0m;

            var candidates = new[] { "valor", "total", "amount", "value", "price", "precio", "importe", "subtotal" };
            var valCol = dt.Columns.Cast<DataColumn>()
                        .FirstOrDefault(c =>
                            c.ColumnName.Equals("Valor", StringComparison.OrdinalIgnoreCase)
                            || candidates.Any(s => c.ColumnName.IndexOf(s, StringComparison.OrdinalIgnoreCase) >= 0)
                        );
            if (valCol == null) return 0m;

            try
            {
                return dt.AsEnumerable().Sum(r =>
                {
                    if (r.IsNull(valCol)) return 0m;
                    var o = r[valCol];
                    if (o is decimal d) return d;
                    if (o is double db) return (decimal)db;
                    if (o is int i) return (decimal)i;
                    if (decimal.TryParse(Convert.ToString(o, CultureInfo.CurrentCulture), NumberStyles.Number, CultureInfo.CurrentCulture, out var parsed)) return parsed;
                    if (decimal.TryParse(Convert.ToString(o, CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out parsed)) return parsed;
                    var cleaned = Regex.Replace(Convert.ToString(o) ?? string.Empty, @"[^\d\-\+\,\.]", string.Empty);
                    if (decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out parsed)) return parsed;
                    return 0m;
                });
            }
            catch { return 0m; }
        }

        private static decimal AverageSafe(DataTable dt, string columnName)
        {
            if (dt == null) return 0m;

            var priceCandidates = new[] { "precio_unitario", "preciounitario", "precio_unit", "unit_price", "price", "precio", "unitprice", "precio_unit", "importe", "cost" };

            var col = dt.Columns.Cast<DataColumn>()
                     .FirstOrDefault(c =>
                         c.ColumnName.Equals(columnName, StringComparison.OrdinalIgnoreCase)
                         || priceCandidates.Any(s => c.ColumnName.IndexOf(s, StringComparison.OrdinalIgnoreCase) >= 0)
                     );

            if (col == null) return 0m;

            var nums = dt.AsEnumerable().Where(r => !r.IsNull(col)).Select(r => r.Field<object>(col.ColumnName)).ToList();
            if (!nums.Any()) return 0m;
            try
            {
                var decimals = nums.Select(o =>
                {
                    if (o is decimal d) return d;
                    if (o is double db) return (decimal)db;
                    if (o is int i) return (decimal)i;
                    if (decimal.TryParse(Convert.ToString(o, CultureInfo.CurrentCulture), NumberStyles.Number, CultureInfo.CurrentCulture, out var parsed)) return parsed;
                    if (decimal.TryParse(Convert.ToString(o, CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out parsed)) return parsed;
                    var cleaned = Regex.Replace(Convert.ToString(o) ?? string.Empty, @"[^\d\-\+\,\.]", string.Empty);
                    if (decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out parsed)) return parsed;
                    return 0m;
                }).Where(x => x != 0m).ToList();

                if (!decimals.Any()) return 0m;
                return decimals.Average();
            }
            catch { return 0m; }
        }

        private void GroupSummaryForm_Load(object sender, EventArgs e)
        {
            ddvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (chartSummary.ChartAreas.Count > 0)
            {
                var ca = chartSummary.ChartAreas[0];
                ca.AxisX.MajorGrid.Enabled = false;
                ca.AxisX.MinorGrid.Enabled = false;
                ca.AxisY.MajorGrid.Enabled = false;
                ca.AxisY.MinorGrid.Enabled = false;
                ca.InnerPlotPosition = new ElementPosition(6, 8, 88, 82);
                ca.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            }

            if (chartTotal.ChartAreas.Count > 0)
            {
                var ca2 = chartTotal.ChartAreas[0];
                ca2.AxisX.MajorGrid.Enabled = false;
                ca2.AxisX.MinorGrid.Enabled = false;
                ca2.AxisY.MajorGrid.Enabled = false;
                ca2.AxisY.MinorGrid.Enabled = false;
                ca2.InnerPlotPosition = new ElementPosition(6, 8, 88, 82);
                ca2.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            }
        }

        private void SelectCurrentAndClose()
        {
            if (ddvSummary.CurrentRow?.DataBoundItem is CategorySummary cs)
            {
                // devolver la clave original para que Form1 encuentre el grupo en el diccionario
                SelectedCategory = cs.Key;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        // Gráficas dinámicas: usan la lista resumen ya calculada (_summaryList)
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            using var _wait = new WaitCursorScope();
            const int defaultTopN = 10;
            var ordered = _summaryList.OrderByDescending(x => x.Cantidad).ToList();
            var topCount = Math.Min(defaultTopN, ordered.Count);
            var toDisplay = ordered.Take(topCount).ToList();

            if (!toDisplay.Any())
            {
                chartSummary.Series.Clear();
                chartTotal.Series.Clear();
                return;
            }

            // Usar la columna 'Categoria' procesada (solo valores) como etiquetas X
            var categories = toDisplay.Select(s => s.Categoria).ToArray();
            var cantidades = toDisplay.Select(s => s.Cantidad).ToArray();
            var totales = toDisplay.Select(s => (double)s.SumaValor).ToArray();

            var culture = CultureInfo.GetCultureInfo("es-ES");

            // Cantidad
            chartSummary.Series.Clear();
            var ca1 = chartSummary.ChartAreas[0];
            ca1.AxisX.MajorGrid.Enabled = false;
            ca1.AxisY.MajorGrid.Enabled = true;
            var sCantidad = new Series("Cantidad")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                YValueType = ChartValueType.Int32,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 8F),
                LabelForeColor = Color.Black,
                IsXValueIndexed = true
            };
            sCantidad["PointWidth"] = "0.45";
            chartSummary.Series.Add(sCantidad);
            ca1.AxisX.LabelStyle.Angle = -45;
            ca1.AxisX.Interval = 1;
            sCantidad.Points.DataBindXY(categories, cantidades);
            for (int i = 0; i < sCantidad.Points.Count; i++)
            {
                var val = sCantidad.Points[i].YValues[0];
                sCantidad.Points[i].Label = ((int)val).ToString("N0", culture);
            }

            // Total (dinero)
            chartTotal.Series.Clear();
            var ca2 = chartTotal.ChartAreas[0];
            ca2.AxisX.MajorGrid.Enabled = false;
            ca2.AxisY.MajorGrid.Enabled = true;
            var sTotal = new Series("Total")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                YValueType = ChartValueType.Double,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 8F),
                LabelForeColor = Color.Black,
                IsXValueIndexed = true
            };
            sTotal["PointWidth"] = "0.45";
            chartTotal.Series.Add(sTotal);
            ca2.AxisX.LabelStyle.Angle = -45;
            ca2.AxisX.Interval = 1;
            sTotal.Points.DataBindXY(categories, totales);
            for (int i = 0; i < sTotal.Points.Count; i++)
            {
                var val = sTotal.Points[i].YValues[0];
                sTotal.Points[i].Label = ((double)val).ToString("C0", culture);
            }

            void AjustaEjeY(ChartArea ca, Series serie, bool isCurrency)
            {
                if (serie.Points.Count == 0) return;
                var maxVal = serie.Points.Max(p => p.YValues[0]);
                ca.AxisY.Minimum = 0;
                ca.AxisY.Maximum = Math.Ceiling(maxVal * 1.12);
                double interval = Math.Max(1.0, Math.Ceiling((ca.AxisY.Maximum) / 5.0));
                ca.AxisY.Interval = interval;
                ca.AxisY.LabelStyle.Format = isCurrency ? "C0" : "N0";
            }

            AjustaEjeY(ca1, sCantidad, false);
            AjustaEjeY(ca2, sTotal, true);

            chartSummary.Titles.Clear();
            chartTotal.Titles.Clear();
            if (_summaryList.Count > topCount)
            {
                chartSummary.Titles.Add($"Top {topCount} por cantidad ({_summaryList.Count} grupos)");
                chartTotal.Titles.Add($"Top {topCount} por total ({_summaryList.Count} grupos)");
            }

            chartSummary.Invalidate();
            chartTotal.Invalidate();
        }
    }

    public class CategorySummary
    {
        // Key = clave original del grupo (ej. "ColA=valA | ColB=valB")
        public string Key { get; set; } = string.Empty;
        // Categoria = texto para mostrar (solo valores: "valA | valB")
        public string Categoria { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal SumaValor { get; set; }
        public decimal PromedioPrecioUnitario { get; set; }
    }
}
