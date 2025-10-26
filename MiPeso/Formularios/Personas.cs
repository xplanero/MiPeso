using System;
using System.Linq;
using System.Windows.Forms;
using MiPeso.Data;
using MiPeso.Models;

namespace MiPeso.Formularios
{
    public partial class Personas : Form
    {
        private readonly PersonaRepository _repo = new PersonaRepository();
        private readonly BindingSource _bs = new BindingSource();

        public Personas()
        {
            InitializeComponent();
            Load += Personas_Load;

            btnBuscar.Click += (_, __) => CargarPersonas(txtBuscar.Text.Trim());
            txtBuscar.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) CargarPersonas(txtBuscar.Text.Trim()); };
            btnAñadir.Click += BtnAñadir_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            // Pesadas button
            btnPesadas.Click += BtnPesadas_Click;
            dgvPersonas.DoubleClick += (_, __) => BtnEditar_Click(null, EventArgs.Empty);
        }

        private void Personas_Load(object? sender, EventArgs e)
        {
            // Preferir columnas definidas en Designer, pero caer a AutoGenerateColumns si no existen.
            dgvPersonas.AutoGenerateColumns = false;
            CargarPersonas();
        }

        private void CargarPersonas(string filtro = null)
        {
            try
            {
                var lista = _repo.GetAll(filtro).ToList();

                // Si el Designer no ha creado columnas (Columns.Count == 0), permitimos autogenerarlas.
                bool hadNoColumns = dgvPersonas.Columns.Count == 0;
                if (hadNoColumns)
                    dgvPersonas.AutoGenerateColumns = true;

                _bs.DataSource = lista;
                dgvPersonas.DataSource = _bs;

                // Si usamos autogeneración, aplicar formato/ocultado básico
                if (hadNoColumns)
                {
                    if (dgvPersonas.Columns.Contains("Id"))
                        dgvPersonas.Columns["Id"].Visible = false;

                    if (dgvPersonas.Columns.Contains("FechaNacimiento"))
                        dgvPersonas.Columns["FechaNacimiento"].DefaultCellStyle.Format = "yyyy-MM-dd";

                    // Ajustes de anchura razonables
                    if (dgvPersonas.Columns.Contains("Nombre"))
                        dgvPersonas.Columns["Nombre"].Width = 200;
                    if (dgvPersonas.Columns.Contains("PrimerApellido"))
                        dgvPersonas.Columns["PrimerApellido"].Width = 200;
                    if (dgvPersonas.Columns.Contains("Documento"))
                        dgvPersonas.Columns["Documento"].Width = 140;
                }
                else
                {
                    // Ocultar Id si el Designer lo dejó visible por error
                    if (dgvPersonas.Columns.Contains("Id"))
                        dgvPersonas.Columns["Id"].Visible = false;
                }

                dgvPersonas.AutoResizeColumns();

                // seleccionar la primera fila si existe (primera celda visible para evitar excepción)
                if (dgvPersonas.Rows.Count > 0)
                {
                    var firstRow = dgvPersonas.Rows[0];

                    // limpiar selección previa
                    dgvPersonas.ClearSelection();

                    // buscar primer índice de columna visible
                    int visibleCellIndex = -1;
                    for (int i = 0; i < firstRow.Cells.Count; i++)
                    {
                        if (dgvPersonas.Columns.Count > i)
                        {
                            if (dgvPersonas.Columns[i].Visible)
                            {
                                visibleCellIndex = i;
                                break;
                            }
                        }
                        else
                        {
                            visibleCellIndex = i;
                            break;
                        }
                    }

                    if (visibleCellIndex >= 0)
                    {
                        dgvPersonas.CurrentCell = firstRow.Cells[visibleCellIndex];
                        firstRow.Selected = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando personas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Persona? GetSelectedPersona()
        {
            return _bs.Current as Persona;
        }

        private void BtnAñadir_Click(object? sender, EventArgs e)
        {
            var nuevo = new Persona { FechaNacimiento = DateTime.Today, Altura = 1.70 };
            using var dlg = new PersonaEdit(nuevo, isNew: true);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    var id = _repo.Create(dlg.Persona);
                    dlg.Persona.Id = id;
                    CargarPersonas(txtBuscar.Text.Trim());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creando persona: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            var sel = GetSelectedPersona();
            if (sel == null)
            {
                MessageBox.Show("Selecciona una persona para editar.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var copia = new Persona
            {
                Id = sel.Id,
                Nombre = sel.Nombre,
                PrimerApellido = sel.PrimerApellido,
                SegundoApellido = sel.SegundoApellido,
                TipoDocumento = sel.TipoDocumento,
                Documento = sel.Documento,
                FechaNacimiento = sel.FechaNacimiento,
                Altura = sel.Altura,
                Direccion = sel.Direccion,
                CodigoPostal = sel.CodigoPostal,
                Ciudad = sel.Ciudad,
                Provincia = sel.Provincia,
                Pais = sel.Pais,
                Telefono = sel.Telefono
            };

            using var dlg = new PersonaEdit(copia, isNew: false);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _repo.Update(dlg.Persona);
                    CargarPersonas(txtBuscar.Text.Trim());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error guardando cambios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            var sel = GetSelectedPersona();
            if (sel == null)
            {
                MessageBox.Show("Selecciona una persona para eliminar.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var nombre = $"{sel.Nombre} {sel.PrimerApellido}";
            var dr = MessageBox.Show($"¿Eliminar a {nombre}? Esta operación no se puede deshacer.", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr != DialogResult.Yes) return;

            try
            {
                _repo.Delete(sel.Id);
                CargarPersonas(txtBuscar.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error eliminando persona: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPesadas_Click(object? sender, EventArgs e)
        {
            var sel = GetSelectedPersona();
            if (sel == null)
            {
                MessageBox.Show("Selecciona una persona.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new Pesos(sel.Id, $"{sel.Nombre} {sel.PrimerApellido}");
            dlg.ShowDialog(this);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarPersonas(txtBuscar.Text.Trim());
            if (dgvPersonas.Rows.Count > 0)
                dgvPersonas.Focus();
        }
    }
}