using System;

namespace MiPeso.Models
{
    public class Peso
    {
        public long Id { get; set; }
        public DateTime Fecha { get; set; }
        public long PersonaId { get; set; }
        public double PesoKg { get; set; }
        public double Imc { get; set; }
        public double GrasaCorporal { get; set; }
        public double PerdidaGrasa { get; set; }
        public double GrasaSubcutanea { get; set; }
        public double GrasaVisceral { get; set; }
        public double AguaCorporal { get; set; }
        public double MusculoEsqueletico { get; set; }
        public double MasaMuscular { get; set; }
        public double MasaEsqueletica { get; set; }
        public double Proteina { get; set; }
        public double Bmr { get; set; }
        public double EdadCorporal { get; set; }
    }
}