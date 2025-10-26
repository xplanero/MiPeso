namespace MiPeso.Formularios
{
    partial class Personas
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnAñadir = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnPesadas = new Button();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            dgvPersonas = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colPrimerApellido = new DataGridViewTextBoxColumn();
            colDocumento = new DataGridViewTextBoxColumn();
            colFechaNacimiento = new DataGridViewTextBoxColumn();
            colCiudad = new DataGridViewTextBoxColumn();
            colTelefono = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvPersonas).BeginInit();
            SuspendLayout();
            // 
            // btnAñadir
            // 
            btnAñadir.Location = new Point(18, 500);
            btnAñadir.Name = "btnAñadir";
            btnAñadir.Size = new Size(120, 42);
            btnAñadir.TabIndex = 3;
            btnAñadir.Text = "Añadir";
            btnAñadir.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(154, 500);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(120, 42);
            btnEditar.TabIndex = 4;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(290, 500);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 42);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnPesadas
            // 
            btnPesadas.Location = new Point(426, 500);
            btnPesadas.Name = "btnPesadas";
            btnPesadas.Size = new Size(120, 42);
            btnPesadas.TabIndex = 6;
            btnPesadas.Text = "Pesadas";
            btnPesadas.UseVisualStyleBackColor = true;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(18, 18);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(420, 43);
            txtBuscar.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(450, 15);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(100, 40);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvPersonas
            // 
            dgvPersonas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPersonas.ColumnHeadersHeight = 52;
            dgvPersonas.Location = new Point(18, 70);
            dgvPersonas.Name = "dgvPersonas";
            dgvPersonas.ReadOnly = true;
            dgvPersonas.RowHeadersWidth = 92;
            dgvPersonas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonas.Size = new Size(980, 420);
            dgvPersonas.TabIndex = 2;
            dgvPersonas.AutoGenerateColumns = false;
            // Añadir columnas y mapear DataPropertyName a las propiedades de Persona
            dgvPersonas.Columns.AddRange(new DataGridViewColumn[] {
                colId,
                colNombre,
                colPrimerApellido,
                colDocumento,
                colFechaNacimiento,
                colCiudad,
                colTelefono
            });
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // colNombre
            // 
            colNombre.DataPropertyName = "Nombre";
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            colNombre.Width = 200;
            // 
            // colPrimerApellido
            // 
            colPrimerApellido.DataPropertyName = "PrimerApellido";
            colPrimerApellido.HeaderText = "Apellido";
            colPrimerApellido.Name = "colPrimerApellido";
            colPrimerApellido.ReadOnly = true;
            colPrimerApellido.Width = 200;
            // 
            // colDocumento
            // 
            colDocumento.DataPropertyName = "Documento";
            colDocumento.HeaderText = "Documento";
            colDocumento.Name = "colDocumento";
            colDocumento.ReadOnly = true;
            colDocumento.Width = 140;
            // 
            // colFechaNacimiento
            // 
            colFechaNacimiento.DataPropertyName = "FechaNacimiento";
            colFechaNacimiento.HeaderText = "Fecha Nac.";
            colFechaNacimiento.Name = "colFechaNacimiento";
            colFechaNacimiento.ReadOnly = true;
            colFechaNacimiento.DefaultCellStyle.Format = "yyyy-MM-dd";
            colFechaNacimiento.Width = 120;
            // 
            // colCiudad
            // 
            colCiudad.DataPropertyName = "Ciudad";
            colCiudad.HeaderText = "Ciudad";
            colCiudad.Name = "colCiudad";
            colCiudad.ReadOnly = true;
            colCiudad.Width = 150;
            // 
            // colTelefono
            // 
            colTelefono.DataPropertyName = "Telefono";
            colTelefono.HeaderText = "Teléfono";
            colTelefono.Name = "colTelefono";
            colTelefono.ReadOnly = true;
            colTelefono.Width = 120;
            // 
            // Personas
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 560);
            Controls.Add(btnPesadas);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAñadir);
            Controls.Add(dgvPersonas);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Name = "Personas";
            Text = "Personas";
            ((System.ComponentModel.ISupportInitialize)dgvPersonas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnAñadir;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnPesadas;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvPersonas;

        // Columnas del DataGridView
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrimerApellido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocumento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFechaNacimiento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCiudad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefono;
    }
}