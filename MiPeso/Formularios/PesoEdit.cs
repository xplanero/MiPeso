using System;
using System.Windows.Forms;
using MiPeso.Models;

namespace MiPeso.Formularios
{
    public partial class PesoEdit : Form
    {
        public Peso Peso { get; private set; }
        private readonly bool _isNew;

        public PesoEdit(Peso peso, bool isNew)
        {
            InitializeComponent();
            Peso = peso ?? throw new ArgumentNullException(nameof(peso));
            _isNew = isNew;

            // Inicializar controles desde el modelo (usa valores por defecto si no hay)
            dtpFecha.Value = Peso.Fecha == default ? DateTime.Today : Peso.Fecha;
            numPeso.Value = Convert.ToDecimal(Peso.PesoKg);
            numImc.Value = Convert.ToDecimal(Peso.Imc);
            numGrasaCorporal.Value = Convert.ToDecimal(Peso.GrasaCorporal);
            numPerdidaGrasa.Value = Convert.ToDecimal(Peso.PerdidaGrasa);
            numGrasaSubcutanea.Value = Convert.ToDecimal(Peso.GrasaSubcutanea);
            numGrasaVisceral.Value = Convert.ToDecimal(Peso.GrasaVisceral);
            numAguaCorporal.Value = Convert.ToDecimal(Peso.AguaCorporal);
            numMusculoEsqueletico.Value = Convert.ToDecimal(Peso.MusculoEsqueletico);
            numMasaMuscular.Value = Convert.ToDecimal(Peso.MasaMuscular);
            numMasaEsqueletica.Value = Convert.ToDecimal(Peso.MasaEsqueletica);
            numProteina.Value = Convert.ToDecimal(Peso.Proteina);
            numBmr.Value = Convert.ToDecimal(Peso.Bmr);
            numEdadCorporal.Value = Convert.ToDecimal(Peso.EdadCorporal);

            Text = isNew ? "Nueva pesada" : "Editar pesada";

            btnAceptar.Click += BtnAceptar_Click;
            btnCancelar.Click += (_, __) => DialogResult = DialogResult.Cancel;
        }

        private void BtnAceptar_Click(object? sender, EventArgs e)
        {
            // Validación mínima: fecha/peso
            if (numPeso.Value <= 0)
            {
                MessageBox.Show("Introduce un peso válido mayor que 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Copiar valores del UI al modelo
            Peso.Fecha = dtpFecha.Value.Date;
            Peso.PesoKg = (double)numPeso.Value;
            Peso.Imc = (double)numImc.Value;
            Peso.GrasaCorporal = (double)numGrasaCorporal.Value;
            Peso.PerdidaGrasa = (double)numPerdidaGrasa.Value;
            Peso.GrasaSubcutanea = (double)numGrasaSubcutanea.Value;
            Peso.GrasaVisceral = (double)numGrasaVisceral.Value;
            Peso.AguaCorporal = (double)numAguaCorporal.Value;
            Peso.MusculoEsqueletico = (double)numMusculoEsqueletico.Value;
            Peso.MasaMuscular = (double)numMasaMuscular.Value;
            Peso.MasaEsqueletica = (double)numMasaEsqueletica.Value;
            Peso.Proteina = (double)numProteina.Value;
            Peso.Bmr = (double)numBmr.Value;
            Peso.EdadCorporal = (double)numEdadCorporal.Value;

            DialogResult = DialogResult.OK;
        }
    }
}