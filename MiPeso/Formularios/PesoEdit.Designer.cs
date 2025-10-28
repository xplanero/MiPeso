namespace MiPeso.Formularios
{
    partial class PesoEdit
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dtpFecha = new DateTimePicker();
            numPeso = new NumericUpDown();
            numImc = new NumericUpDown();
            numGrasaCorporal = new NumericUpDown();
            numPerdidaGrasa = new NumericUpDown();
            numGrasaSubcutanea = new NumericUpDown();
            numGrasaVisceral = new NumericUpDown();
            numAguaCorporal = new NumericUpDown();
            numMusculoEsqueletico = new NumericUpDown();
            numMasaMuscular = new NumericUpDown();
            numMasaEsqueletica = new NumericUpDown();
            numProteina = new NumericUpDown();
            numBmr = new NumericUpDown();
            numEdadCorporal = new NumericUpDown();
            lblFecha = new Label();
            lblPeso = new Label();
            lblImc = new Label();
            lblGrasaCorporal = new Label();
            lblPerdidaGrasa = new Label();
            lblGrasaSubcutanea = new Label();
            lblGrasaVisceral = new Label();
            lblAguaCorporal = new Label();
            lblMusculoEsqueletico = new Label();
            lblMasaMuscular = new Label();
            lblMasaEsqueletica = new Label();
            lblProteina = new Label();
            lblBmr = new Label();
            lblEdadCorporal = new Label();
            btnAceptar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)numPeso).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numImc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGrasaCorporal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPerdidaGrasa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGrasaSubcutanea).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGrasaVisceral).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAguaCorporal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMusculoEsqueletico).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMasaMuscular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMasaEsqueletica).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numProteina).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBmr).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numEdadCorporal).BeginInit();
            SuspendLayout();
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(246, 16);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 43);
            dtpFecha.TabIndex = 0;
            // 
            // numPeso
            // 
            numPeso.DecimalPlaces = 2;
            numPeso.Location = new Point(329, 56);
            numPeso.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numPeso.Name = "numPeso";
            numPeso.Size = new Size(126, 43);
            numPeso.TabIndex = 1;
            // 
            // numImc
            // 
            numImc.DecimalPlaces = 2;
            numImc.Location = new Point(329, 96);
            numImc.Name = "numImc";
            numImc.Size = new Size(126, 43);
            numImc.TabIndex = 2;
            // 
            // numGrasaCorporal
            // 
            numGrasaCorporal.DecimalPlaces = 2;
            numGrasaCorporal.Location = new Point(329, 136);
            numGrasaCorporal.Name = "numGrasaCorporal";
            numGrasaCorporal.Size = new Size(126, 43);
            numGrasaCorporal.TabIndex = 3;
            // 
            // numPerdidaGrasa
            // 
            numPerdidaGrasa.DecimalPlaces = 2;
            numPerdidaGrasa.Location = new Point(329, 176);
            numPerdidaGrasa.Minimum = new decimal(new int[] { 100, 0, 0, int.MinValue });
            numPerdidaGrasa.Name = "numPerdidaGrasa";
            numPerdidaGrasa.Size = new Size(126, 43);
            numPerdidaGrasa.TabIndex = 4;
            // 
            // numGrasaSubcutanea
            // 
            numGrasaSubcutanea.DecimalPlaces = 2;
            numGrasaSubcutanea.Location = new Point(329, 216);
            numGrasaSubcutanea.Name = "numGrasaSubcutanea";
            numGrasaSubcutanea.Size = new Size(126, 43);
            numGrasaSubcutanea.TabIndex = 5;
            // 
            // numGrasaVisceral
            // 
            numGrasaVisceral.DecimalPlaces = 2;
            numGrasaVisceral.Location = new Point(329, 256);
            numGrasaVisceral.Name = "numGrasaVisceral";
            numGrasaVisceral.Size = new Size(126, 43);
            numGrasaVisceral.TabIndex = 6;
            // 
            // numAguaCorporal
            // 
            numAguaCorporal.DecimalPlaces = 2;
            numAguaCorporal.Location = new Point(329, 296);
            numAguaCorporal.Name = "numAguaCorporal";
            numAguaCorporal.Size = new Size(126, 43);
            numAguaCorporal.TabIndex = 7;
            // 
            // numMusculoEsqueletico
            // 
            numMusculoEsqueletico.DecimalPlaces = 2;
            numMusculoEsqueletico.Location = new Point(329, 336);
            numMusculoEsqueletico.Name = "numMusculoEsqueletico";
            numMusculoEsqueletico.Size = new Size(126, 43);
            numMusculoEsqueletico.TabIndex = 8;
            // 
            // numMasaMuscular
            // 
            numMasaMuscular.DecimalPlaces = 2;
            numMasaMuscular.Location = new Point(329, 376);
            numMasaMuscular.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numMasaMuscular.Name = "numMasaMuscular";
            numMasaMuscular.Size = new Size(126, 43);
            numMasaMuscular.TabIndex = 9;
            // 
            // numMasaEsqueletica
            // 
            numMasaEsqueletica.DecimalPlaces = 2;
            numMasaEsqueletica.Location = new Point(329, 416);
            numMasaEsqueletica.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numMasaEsqueletica.Name = "numMasaEsqueletica";
            numMasaEsqueletica.Size = new Size(126, 43);
            numMasaEsqueletica.TabIndex = 10;
            // 
            // numProteina
            // 
            numProteina.DecimalPlaces = 2;
            numProteina.Location = new Point(329, 456);
            numProteina.Name = "numProteina";
            numProteina.Size = new Size(126, 43);
            numProteina.TabIndex = 11;
            // 
            // numBmr
            // 
            numBmr.DecimalPlaces = 2;
            numBmr.Location = new Point(329, 496);
            numBmr.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numBmr.Name = "numBmr";
            numBmr.Size = new Size(126, 43);
            numBmr.TabIndex = 12;
            // 
            // numEdadCorporal
            // 
            numEdadCorporal.DecimalPlaces = 2;
            numEdadCorporal.Location = new Point(329, 536);
            numEdadCorporal.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numEdadCorporal.Name = "numEdadCorporal";
            numEdadCorporal.Size = new Size(126, 43);
            numEdadCorporal.TabIndex = 13;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(12, 16);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(85, 37);
            lblFecha.TabIndex = 100;
            lblFecha.Text = "Fecha";
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Location = new Point(12, 56);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(124, 37);
            lblPeso.TabIndex = 101;
            lblPeso.Text = "Peso (kg)";
            // 
            // lblImc
            // 
            lblImc.AutoSize = true;
            lblImc.Location = new Point(12, 96);
            lblImc.Name = "lblImc";
            lblImc.Size = new Size(65, 37);
            lblImc.TabIndex = 102;
            lblImc.Text = "IMC";
            // 
            // lblGrasaCorporal
            // 
            lblGrasaCorporal.AutoSize = true;
            lblGrasaCorporal.Location = new Point(12, 136);
            lblGrasaCorporal.Name = "lblGrasaCorporal";
            lblGrasaCorporal.Size = new Size(235, 37);
            lblGrasaCorporal.TabIndex = 103;
            lblGrasaCorporal.Text = "Grasa corporal (%)";
            // 
            // lblPerdidaGrasa
            // 
            lblPerdidaGrasa.AutoSize = true;
            lblPerdidaGrasa.Location = new Point(12, 176);
            lblPerdidaGrasa.Name = "lblPerdidaGrasa";
            lblPerdidaGrasa.Size = new Size(178, 37);
            lblPerdidaGrasa.TabIndex = 104;
            lblPerdidaGrasa.Text = "Pérdida grasa";
            // 
            // lblGrasaSubcutanea
            // 
            lblGrasaSubcutanea.AutoSize = true;
            lblGrasaSubcutanea.Location = new Point(12, 216);
            lblGrasaSubcutanea.Name = "lblGrasaSubcutanea";
            lblGrasaSubcutanea.Size = new Size(271, 37);
            lblGrasaSubcutanea.TabIndex = 105;
            lblGrasaSubcutanea.Text = "Grasa subcutánea (%)";
            // 
            // lblGrasaVisceral
            // 
            lblGrasaVisceral.AutoSize = true;
            lblGrasaVisceral.Location = new Point(12, 256);
            lblGrasaVisceral.Name = "lblGrasaVisceral";
            lblGrasaVisceral.Size = new Size(223, 37);
            lblGrasaVisceral.TabIndex = 106;
            lblGrasaVisceral.Text = "Grasa visceral (%)";
            // 
            // lblAguaCorporal
            // 
            lblAguaCorporal.AutoSize = true;
            lblAguaCorporal.Location = new Point(12, 296);
            lblAguaCorporal.Name = "lblAguaCorporal";
            lblAguaCorporal.Size = new Size(230, 37);
            lblAguaCorporal.TabIndex = 107;
            lblAguaCorporal.Text = "Agua corporal (%)";
            // 
            // lblMusculoEsqueletico
            // 
            lblMusculoEsqueletico.AutoSize = true;
            lblMusculoEsqueletico.Location = new Point(12, 336);
            lblMusculoEsqueletico.Name = "lblMusculoEsqueletico";
            lblMusculoEsqueletico.Size = new Size(304, 37);
            lblMusculoEsqueletico.TabIndex = 108;
            lblMusculoEsqueletico.Text = "Músculo esqueletico (%)";
            // 
            // lblMasaMuscular
            // 
            lblMasaMuscular.AutoSize = true;
            lblMasaMuscular.Location = new Point(12, 376);
            lblMasaMuscular.Name = "lblMasaMuscular";
            lblMasaMuscular.Size = new Size(193, 37);
            lblMasaMuscular.TabIndex = 109;
            lblMasaMuscular.Text = "Masa muscular";
            // 
            // lblMasaEsqueletica
            // 
            lblMasaEsqueletica.AutoSize = true;
            lblMasaEsqueletica.Location = new Point(12, 416);
            lblMasaEsqueletica.Name = "lblMasaEsqueletica";
            lblMasaEsqueletica.Size = new Size(220, 37);
            lblMasaEsqueletica.TabIndex = 110;
            lblMasaEsqueletica.Text = "Masa esqueletica";
            // 
            // lblProteina
            // 
            lblProteina.AutoSize = true;
            lblProteina.Location = new Point(12, 456);
            lblProteina.Name = "lblProteina";
            lblProteina.Size = new Size(116, 37);
            lblProteina.TabIndex = 111;
            lblProteina.Text = "Proteína";
            // 
            // lblBmr
            // 
            lblBmr.AutoSize = true;
            lblBmr.Location = new Point(12, 496);
            lblBmr.Name = "lblBmr";
            lblBmr.Size = new Size(72, 37);
            lblBmr.TabIndex = 112;
            lblBmr.Text = "BMR";
            // 
            // lblEdadCorporal
            // 
            lblEdadCorporal.AutoSize = true;
            lblEdadCorporal.Location = new Point(12, 536);
            lblEdadCorporal.Name = "lblEdadCorporal";
            lblEdadCorporal.Size = new Size(183, 37);
            lblEdadCorporal.TabIndex = 113;
            lblEdadCorporal.Text = "Edad corporal";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(72, 602);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(100, 46);
            btnAceptar.TabIndex = 14;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(216, 602);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 46);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // PesoEdit
            // 
            ClientSize = new Size(495, 690);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(numEdadCorporal);
            Controls.Add(lblEdadCorporal);
            Controls.Add(numBmr);
            Controls.Add(lblBmr);
            Controls.Add(numProteina);
            Controls.Add(lblProteina);
            Controls.Add(numMasaEsqueletica);
            Controls.Add(lblMasaEsqueletica);
            Controls.Add(numMasaMuscular);
            Controls.Add(lblMasaMuscular);
            Controls.Add(numMusculoEsqueletico);
            Controls.Add(lblMusculoEsqueletico);
            Controls.Add(numAguaCorporal);
            Controls.Add(lblAguaCorporal);
            Controls.Add(numGrasaVisceral);
            Controls.Add(lblGrasaVisceral);
            Controls.Add(numGrasaSubcutanea);
            Controls.Add(lblGrasaSubcutanea);
            Controls.Add(numPerdidaGrasa);
            Controls.Add(lblPerdidaGrasa);
            Controls.Add(numGrasaCorporal);
            Controls.Add(lblGrasaCorporal);
            Controls.Add(numImc);
            Controls.Add(lblImc);
            Controls.Add(numPeso);
            Controls.Add(lblPeso);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Name = "PesoEdit";
            Text = "Editar pesada";
            ((System.ComponentModel.ISupportInitialize)numPeso).EndInit();
            ((System.ComponentModel.ISupportInitialize)numImc).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGrasaCorporal).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPerdidaGrasa).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGrasaSubcutanea).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGrasaVisceral).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAguaCorporal).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMusculoEsqueletico).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMasaMuscular).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMasaEsqueletica).EndInit();
            ((System.ComponentModel.ISupportInitialize)numProteina).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBmr).EndInit();
            ((System.ComponentModel.ISupportInitialize)numEdadCorporal).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DateTimePicker dtpFecha;
        private NumericUpDown numPeso;
        private NumericUpDown numImc;
        private NumericUpDown numGrasaCorporal;
        private NumericUpDown numPerdidaGrasa;
        private NumericUpDown numGrasaSubcutanea;
        private NumericUpDown numGrasaVisceral;
        private NumericUpDown numAguaCorporal;
        private NumericUpDown numMusculoEsqueletico;
        private NumericUpDown numMasaMuscular;
        private NumericUpDown numMasaEsqueletica;
        private NumericUpDown numProteina;
        private NumericUpDown numBmr;
        private NumericUpDown numEdadCorporal;

        private Label lblFecha;
        private Label lblPeso;
        private Label lblImc;
        private Label lblGrasaCorporal;
        private Label lblPerdidaGrasa;
        private Label lblGrasaSubcutanea;
        private Label lblGrasaVisceral;
        private Label lblAguaCorporal;
        private Label lblMusculoEsqueletico;
        private Label lblMasaMuscular;
        private Label lblMasaEsqueletica;
        private Label lblProteina;
        private Label lblBmr;
        private Label lblEdadCorporal;

        private Button btnAceptar;
        private Button btnCancelar;
    }
}