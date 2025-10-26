using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MiPeso.Formularios
{
    partial class Pesos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblPersona = new Label();
            dgvPesos = new DataGridView();
            btnAñadir = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            chartPesos = new Chart();
            ((ISupportInitialize)dgvPesos).BeginInit();
            ((ISupportInitialize)chartPesos).BeginInit();
            SuspendLayout();
            // 
            // lblPersona
            // 
            lblPersona.AutoSize = true;
            lblPersona.Location = new Point(12, 9);
            lblPersona.Name = "lblPersona";
            lblPersona.Size = new Size(79, 25);
            lblPersona.TabIndex = 0;
            lblPersona.Text = "Persona";
            // 
            // dgvPesos
            // 
            dgvPesos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvPesos.ColumnHeadersHeight = 34;
            dgvPesos.Location = new Point(12, 40);
            dgvPesos.Name = "dgvPesos";
            dgvPesos.ReadOnly = true;
            dgvPesos.RowHeadersWidth = 62;
            dgvPesos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPesos.Size = new Size(1671, 220);
            dgvPesos.TabIndex = 1;
            // 
            // btnAñadir
            // 
            btnAñadir.Location = new Point(12, 270);
            btnAñadir.Name = "btnAñadir";
            btnAñadir.Size = new Size(100, 35);
            btnAñadir.TabIndex = 2;
            btnAñadir.Text = "Añadir";
            btnAñadir.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(124, 270);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(100, 35);
            btnEditar.TabIndex = 3;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(236, 270);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 35);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // chartPesos
            // 
            chartPesos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartPesos.Location = new Point(12, 320);
            chartPesos.Name = "chartPesos";
            chartPesos.Size = new Size(1671, 220);
            chartPesos.TabIndex = 5;
            chartPesos.Text = "chartPesos";
            // 
            // Pesos
            // 
            ClientSize = new Size(1695, 560);
            Controls.Add(chartPesos);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAñadir);
            Controls.Add(dgvPesos);
            Controls.Add(lblPersona);
            Name = "Pesos";
            Text = "Pesadas";
            ((ISupportInitialize)dgvPesos).EndInit();
            ((ISupportInitialize)chartPesos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblPersona;
        private DataGridView dgvPesos;
        private Button btnAñadir;
        private Button btnEditar;
        private Button btnEliminar;
        private Chart chartPesos;

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colPeso;
        private DataGridViewTextBoxColumn colImc;
        private DataGridViewTextBoxColumn colGrasaCorporal;
        private DataGridViewTextBoxColumn colPerdidaGrasa;
        private DataGridViewTextBoxColumn colGrasaSubcutanea;
        private DataGridViewTextBoxColumn colGrasaVisceral;
        private DataGridViewTextBoxColumn colAguaCorporal;
        private DataGridViewTextBoxColumn colMusculoEsqueletico;
        private DataGridViewTextBoxColumn colMasaMuscular;
        private DataGridViewTextBoxColumn colMasaEsqueletica;
        private DataGridViewTextBoxColumn colProteina;
        private DataGridViewTextBoxColumn colBmr;
        private DataGridViewTextBoxColumn colEdadCorporal;
    }
}