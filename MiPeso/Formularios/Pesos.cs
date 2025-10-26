using System;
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

            // IMC como serie opcional
            if (ordered.Any(x => x.Imc > 0))
            {
                var seriesImc = new Series("IMC")
                {
                    ChartType = SeriesChartType.Line,
                    XValueType = ChartValueType.DateTime,
                    BorderDashStyle = ChartDashStyle.Dash,
                    BorderWidth = 1,
                    Color = Color.OrangeRed
                };
                seriesImc.ToolTip = "Fecha: #VALX{yyyy-MM-dd}\nIMC: #VALY";

                foreach (var p in ordered)
                {
                    if (p.Fecha == DateTime.MinValue) continue;
                    seriesImc.Points.AddXY(p.Fecha, p.Imc);
                }

                chartPesos.Series.Add(seriesImc);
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