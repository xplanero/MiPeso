namespace MiPeso.Formularios
{
    partial class PersonaEdit
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            txtNombre = new TextBox();
            txtPrimerApellido = new TextBox();
            txtSegundoApellido = new TextBox();
            cmbTipoDocumento = new ComboBox();
            txtDocumento = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            numAltura = new NumericUpDown();
            txtDireccion = new TextBox();
            txtCodigoPostal = new TextBox();
            txtCiudad = new TextBox();
            txtProvincia = new TextBox();
            txtPais = new TextBox();
            txtTelefono = new TextBox();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numAltura).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(20, 20);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre";
            txtNombre.Size = new Size(360, 33);
            txtNombre.TabIndex = 0;
            // 
            // txtPrimerApellido
            // 
            txtPrimerApellido.Location = new Point(406, 20);
            txtPrimerApellido.Name = "txtPrimerApellido";
            txtPrimerApellido.PlaceholderText = "Primer apellido";
            txtPrimerApellido.Size = new Size(360, 33);
            txtPrimerApellido.TabIndex = 1;
            // 
            // txtSegundoApellido
            // 
            txtSegundoApellido.Location = new Point(799, 20);
            txtSegundoApellido.Name = "txtSegundoApellido";
            txtSegundoApellido.PlaceholderText = "Segundo apellido";
            txtSegundoApellido.Size = new Size(360, 33);
            txtSegundoApellido.TabIndex = 2;
            // 
            // cmbTipoDocumento
            // 
            cmbTipoDocumento.Items.AddRange(new object[] { "DNI", "NIE", "PASAPORTE" });
            cmbTipoDocumento.Location = new Point(20, 82);
            cmbTipoDocumento.Name = "cmbTipoDocumento";
            cmbTipoDocumento.Size = new Size(180, 33);
            cmbTipoDocumento.TabIndex = 3;
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(233, 84);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.PlaceholderText = "Documento";
            txtDocumento.Size = new Size(170, 33);
            txtDocumento.TabIndex = 4;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(459, 84);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(180, 33);
            dtpFechaNacimiento.TabIndex = 5;
            // 
            // numAltura
            // 
            numAltura.DecimalPlaces = 2;
            numAltura.Location = new Point(799, 82);
            numAltura.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            numAltura.Name = "numAltura";
            numAltura.Size = new Size(120, 33);
            numAltura.TabIndex = 6;
            numAltura.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(233, 159);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.PlaceholderText = "Dirección";
            txtDireccion.Size = new Size(360, 33);
            txtDireccion.TabIndex = 8;
            // 
            // txtCodigoPostal
            // 
            txtCodigoPostal.Location = new Point(888, 159);
            txtCodigoPostal.Name = "txtCodigoPostal";
            txtCodigoPostal.PlaceholderText = "C.P.";
            txtCodigoPostal.Size = new Size(120, 33);
            txtCodigoPostal.TabIndex = 11;
            // 
            // txtCiudad
            // 
            txtCiudad.Location = new Point(643, 159);
            txtCiudad.Name = "txtCiudad";
            txtCiudad.PlaceholderText = "Ciudad";
            txtCiudad.Size = new Size(180, 33);
            txtCiudad.TabIndex = 9;
            // 
            // txtProvincia
            // 
            txtProvincia.Location = new Point(643, 227);
            txtProvincia.Name = "txtProvincia";
            txtProvincia.PlaceholderText = "Provincia";
            txtProvincia.Size = new Size(170, 33);
            txtProvincia.TabIndex = 10;
            // 
            // txtPais
            // 
            txtPais.Location = new Point(888, 227);
            txtPais.Name = "txtPais";
            txtPais.PlaceholderText = "País";
            txtPais.Size = new Size(220, 33);
            txtPais.TabIndex = 12;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(20, 159);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "Teléfono";
            txtTelefono.Size = new Size(180, 33);
            txtTelefono.TabIndex = 7;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(32, 264);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(187, 68);
            btnOk.TabIndex = 13;
            btnOk.Text = "OK";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(310, 264);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(192, 68);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancelar";
            // 
            // PersonaEdit
            // 
            ClientSize = new Size(1171, 383);
            Controls.Add(txtNombre);
            Controls.Add(txtPrimerApellido);
            Controls.Add(txtSegundoApellido);
            Controls.Add(cmbTipoDocumento);
            Controls.Add(txtDocumento);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(numAltura);
            Controls.Add(txtTelefono);
            Controls.Add(txtDireccion);
            Controls.Add(txtCiudad);
            Controls.Add(txtProvincia);
            Controls.Add(txtCodigoPostal);
            Controls.Add(txtPais);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Name = "PersonaEdit";
            Text = "Editar Persona";
            ((System.ComponentModel.ISupportInitialize)numAltura).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtPrimerApellido;
        private System.Windows.Forms.TextBox txtSegundoApellido;
        private System.Windows.Forms.ComboBox cmbTipoDocumento;
        private System.Windows.Forms.TextBox txtDocumento;
        private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
        private System.Windows.Forms.NumericUpDown numAltura;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.TextBox txtCodigoPostal;
        private System.Windows.Forms.TextBox txtCiudad;
        private System.Windows.Forms.TextBox txtProvincia;
        private System.Windows.Forms.TextBox txtPais;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}