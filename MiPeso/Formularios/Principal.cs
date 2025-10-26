using System;
using System.Windows.Forms;
using MiPeso.Formularios;

namespace MiPeso
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void personasToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // Open Personas form (non-modal). If you prefer modal use ShowDialog().
            var f = new Personas();
            f.Show();
        }

        
    }
}
