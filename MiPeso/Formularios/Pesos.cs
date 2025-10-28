using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;
using MiPeso.Data;
using MiPeso.Models;

namespace MiPeso.Formularios
{
    public partial class Pesos : Form
    {
        private readonly PesoRepository _repo = new PesoRepository();
        private readonly BindingSource _bs = new BindingSource();
        private readonly long _personaId;

        public Pesos(long personaId, string personaNombre)
        {
            InitializeComponent();
            _personaId = personaId;
            lblPersona.Text = personaNombre;
            Load += Pesos_Load;

            btnAñadir.Click += BtnAñadir_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnExport.Click += BtnExport_Click;
        }

        private void Pesos_Load(object? sender, EventArgs e)
        {
            dgvPesos.AutoGenerateColumns = false;
            CargarPesos();
        }

        private void CargarPesos()
        {
            try
            {
                // Obtener datos
                var lista = _repo.GetAll(_personaId).ToList();

                // Si no hay columnas definidas en el DataGridView, permitir autogenerarlas
                bool hadNoColumns = dgvPesos.Columns.Count == 0;
                if (hadNoColumns)
                    dgvPesos.AutoGenerateColumns = true;

                // Bind
                _bs.DataSource = lista;
                dgvPesos.DataSource = _bs;

                // Formateo: ocultar Id y ajustar Fecha/numéricos si existen
                if (dgvPesos.Columns.Contains("Id"))
                    dgvPesos.Columns["Id"].Visible = false;

                if (dgvPesos.Columns.Contains("Fecha"))
                    dgvPesos.Columns["Fecha"].DefaultCellStyle.Format = "yyyy-MM-dd";

                string[] numericCols = {
                    "PesoKg","Imc","GrasaCorporal","PerdidaGrasa","GrasaSubcutanea","GrasaVisceral",
                    "AguaCorporal","MusculoEsqueletico","MasaMuscular","MasaEsqueletica","Proteina","Bmr","EdadCorporal"
                };

                foreach (var name in numericCols)
                {
                    if (dgvPesos.Columns.Contains(name))
                    {
                        var col = dgvPesos.Columns[name];
                        col.DefaultCellStyle.Format = "N2";
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        if (col.Width < 80) col.Width = 90;
                    }
                }

                dgvPesos.AutoResizeColumns();

                // Dibujar gráfica
                DrawChart(lista);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en CargarPesos(): " + ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            try
            {
                var list = _repo.GetAll(_personaId).OrderBy(p => p.Fecha).ToList();
                if (list.Count == 0)
                {
                    MessageBox.Show("No hay pesadas para exportar.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var sfd = new SaveFileDialog();
                sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                sfd.FileName = $"pesadas_{_personaId}_{DateTime.Now:yyyyMMdd}.csv";
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                using var sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8);
                // Header
                sw.WriteLine("Fecha;PesoKg;IMC;GrasaCorporal;PerdidaGrasa;GrasaSubcutanea;GrasaVisceral;AguaCorporal;MusculoEsqueletico;MasaMuscular;MasaEsqueletica;Proteina;BMR;EdadCorporal");
                foreach (var p in list)
                {
                    sw.WriteLine($"{p.Fecha:yyyy-MM-dd};{p.PesoKg:F2};{p.Imc:F2};{p.GrasaCorporal:F2};{p.PerdidaGrasa:F2};{p.GrasaSubcutanea:F2};{p.GrasaVisceral:F2};{p.AguaCorporal:F2};{p.MusculoEsqueletico:F2};{p.MasaMuscular:F2};{p.MasaEsqueletica:F2};{p.Proteina:F2};{p.Bmr:F2};{p.EdadCorporal:F2}");
                }

                MessageBox.Show("Exportación completada.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exportando: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawChart(System.Collections.Generic.IEnumerable<Peso> lista)
        {
            chartPesos.Series.Clear();
            chartPesos.ChartAreas.Clear();
            chartPesos.Titles.Clear();

            var area = new ChartArea("MainArea");
            area.AxisX.LabelStyle.Format = "yyyy-MM-dd";
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            chartPesos.ChartAreas.Add(area);

            var series = new Series("Peso")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.DateTime,
                BorderWidth = 2,
                Color = Color.DodgerBlue
            };
            series.ToolTip = "Fecha: #VALX{yyyy-MM-dd}\nPeso: #VALY kg";

            var ordered = lista.OrderBy(p => p.Fecha).ToList();
            foreach (var p in ordered)
            {
                if (p.Fecha == DateTime.MinValue) continue;
                series.Points.AddXY(p.Fecha, p.PesoKg);
            }

            chartPesos.Series.Add(series);

            // IMC como serie opcional. Use secondary Y axis with independent scale.
            if (ordered.Any(x => x.Imc > 0))
            {
                var imcValues = ordered.Select(p => p.Imc)
                    .Where(v => !double.IsNaN(v) && !double.IsInfinity(v))
                    .ToList();

                double imcMinVal = imcValues.Count > 0 ? imcValues.Min() : 0.0;
                double imcMaxVal = imcValues.Count > 0 ? imcValues.Max() : 1.0;
                double imcRange = imcMaxVal - imcMinVal;
                double imcPad = imcRange <= 0 ? Math.Max(Math.Abs(imcMinVal) * 0.1, 1.0) : imcRange * 0.1;

                int imcMin = (int)Math.Floor(imcMinVal - imcPad);
                int imcMax = (int)Math.Ceiling(imcMaxVal + imcPad);
                if (imcMin == imcMax)
                {
                    imcMin -= 1;
                    imcMax += 1;
                }
                int imcInterval = Math.Max(1, (int)Math.Ceiling((double)(imcMax - imcMin) / 10.0));

                var seriesImc = new Series("IMC")
                {
                    ChartType = SeriesChartType.Line,
                    XValueType = ChartValueType.DateTime,
                    BorderDashStyle = ChartDashStyle.Dash,
                    BorderWidth = 1,
                    Color = Color.OrangeRed,
                    YAxisType = AxisType.Secondary
                };
                seriesImc.ToolTip = "Fecha: #VALX{yyyy-MM-dd}\nIMC: #VALY";

                foreach (var p in ordered)
                {
                    if (p.Fecha == DateTime.MinValue) continue;
                    seriesImc.Points.AddXY(p.Fecha, p.Imc);
                }

                // Configure secondary axis on the main ChartArea
                area.AxisY2.Enabled = AxisEnabled.True;
                area.AxisY2.Minimum = imcMin;
                area.AxisY2.Maximum = imcMax;
                area.AxisY2.Interval = imcInterval;

                chartPesos.Series.Add(seriesImc);
            }

            // Adjust primary Y axis to nearest integer bounds with ~10% padding above/below
            try
            {
                var values = ordered
                    .SelectMany(p => new double[] { p.PesoKg /*, p.Imc - keep primary axis for weight only */ })
                    .Where(v => !double.IsNaN(v) && !double.IsInfinity(v))
                    .ToList();

                // ignore non-positive values only if there are positive ones; otherwise keep zeros
                if (values.Count == 0)
                {
                    area.AxisY.Minimum = 0;
                    area.AxisY.Maximum = 1;
                    area.AxisY.Interval = 1;
                }
                else
                {
                    // If there are both zeros and positives, keep positives for min/max
                    var positive = values.Where(v => v > 0).ToList();
                    var useValues = positive.Count > 0 ? positive : values;

                    double minVal = useValues.Min();
                    double maxVal = useValues.Max();
                    double range = maxVal - minVal;

                    double pad = range <= 0 ? Math.Max(Math.Abs(minVal) * 0.1, 1.0) : range * 0.1;

                    double yMinD = minVal - pad;
                    double yMaxD = maxVal + pad;

                    // Round to nearest integer bounds: floor for min, ceil for max
                    int yMin = (int)Math.Floor(yMinD);
                    int yMax = (int)Math.Ceiling(yMaxD);

                    if (yMin == yMax)
                    {
                        yMin = yMin - 1;
                        yMax = yMax + 1;
                    }

                    area.AxisY.Minimum = yMin;
                    area.AxisY.Maximum = yMax;

                    // Choose an integer interval roughly dividing into ~8-12 ticks
                    int interval = (int)Math.Ceiling((double)(yMax - yMin) / 10.0);
                    if (interval < 1) interval = 1;
                    area.AxisY.Interval = interval;
                }
            }
            catch
            {
                // If anything fails, fall back to automatic scaling
                area.AxisY.Minimum = Double.NaN;
                area.AxisY.Maximum = Double.NaN;
            }

            chartPesos.Legends.Clear();
            chartPesos.Legends.Add(new Legend { Docking = Docking.Top });

            chartPesos.Titles.Add("Evolución del peso");
            chartPesos.Invalidate();
        }

        private void BtnAñadir_Click(object? sender, EventArgs e)
        {
            var p = new Peso { PersonaId = _personaId, Fecha = DateTime.Today };
            using var dlg = new PesoEdit(p, isNew: true);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                _repo.Create(dlg.Peso);
                CargarPesos();
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (!(_bs.Current is Peso sel))
            {
                MessageBox.Show("Selecciona una pesada.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var copia = _repo.GetById(sel.Id);
            if (copia == null) return;

            using var dlg = new PesoEdit(copia, isNew: false);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                _repo.Update(dlg.Peso);
                CargarPesos();
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (!(_bs.Current is Peso sel))
            {
                MessageBox.Show("Selecciona una pesada.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var dr = MessageBox.Show($"Eliminar la pesada del {sel.Fecha:yyyy-MM-dd}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr != DialogResult.Yes) return;

            _repo.Delete(sel.Id);
            CargarPesos();
        }
    }
}