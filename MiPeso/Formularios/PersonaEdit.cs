using System;
using System.Windows.Forms;
using MiPeso.Models;

namespace MiPeso.Formularios
{
    public partial class PersonaEdit : Form
    {
        public Persona Persona { get; private set; }
        private readonly bool _isNew;

        public PersonaEdit(Persona persona, bool isNew)
        {
            InitializeComponent();
            Persona = persona ?? throw new ArgumentNullException(nameof(persona));
            _isNew = isNew;

            // cargar valores en los controles
            txtNombre.Text = Persona.Nombre;
            txtPrimerApellido.Text = Persona.PrimerApellido;
            txtSegundoApellido.Text = Persona.SegundoApellido;
            cmbTipoDocumento.Text = Persona.TipoDocumento;
            txtDocumento.Text = Persona.Documento;
            dtpFechaNacimiento.Value = Persona.FechaNacimiento == DateTime.MinValue ? DateTime.Today : Persona.FechaNacimiento;
            numAltura.Value = Convert.ToDecimal(Persona.Altura <= 0 ? 1.70m : Convert.ToDecimal(Persona.Altura));
            txtDireccion.Text = Persona.Direccion;
            txtCodigoPostal.Text = Persona.CodigoPostal;
            txtCiudad.Text = Persona.Ciudad;
            txtProvincia.Text = Persona.Provincia;
            txtPais.Text = Persona.Pais;
            txtTelefono.Text = Persona.Telefono;

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (_, __) => DialogResult = DialogResult.Cancel;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPrimerApellido.Text))
            {
                MessageBox.Show("Primer apellido es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrimerApellido.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(cmbTipoDocumento.Text) || string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                MessageBox.Show("Tipo de documento y documento son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipoDocumento.Focus();
                return;
            }
            if (dtpFechaNacimiento.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Fecha de nacimiento no puede ser futura.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaNacimiento.Focus();
                return;
            }
            if (numAltura.Value <= 0)
            {
                MessageBox.Show("Altura debe ser mayor que 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numAltura.Focus();
                return;
            }

            // Aplicar cambios al objeto Persona
            Persona.Nombre = txtNombre.Text.Trim();
            Persona.PrimerApellido = txtPrimerApellido.Text.Trim();
            Persona.SegundoApellido = string.IsNullOrWhiteSpace(txtSegundoApellido.Text) ? null : txtSegundoApellido.Text.Trim();
            Persona.TipoDocumento = cmbTipoDocumento.Text.Trim();
            Persona.Documento = txtDocumento.Text.Trim();
            Persona.FechaNacimiento = dtpFechaNacimiento.Value.Date;
            Persona.Altura = Convert.ToDouble(numAltura.Value);
            Persona.Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim();
            Persona.CodigoPostal = string.IsNullOrWhiteSpace(txtCodigoPostal.Text) ? null : txtCodigoPostal.Text.Trim();
            Persona.Ciudad = string.IsNullOrWhiteSpace(txtCiudad.Text) ? null : txtCiudad.Text.Trim();
            Persona.Provincia = string.IsNullOrWhiteSpace(txtProvincia.Text) ? null : txtProvincia.Text.Trim();
            Persona.Pais = string.IsNullOrWhiteSpace(txtPais.Text) ? null : txtPais.Text.Trim();
            Persona.Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}