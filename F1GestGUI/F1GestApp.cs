using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class F1GestApp : F1GestFormBase
    {
        public F1GestApp()
        {
            InitializeComponent();
        }

        public F1GestApp(IF1GestService s) : base(s)
        {
            InitializeComponent();
        }

        private void inicializarBDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                service.DBInitialization();
                MessageBox.Show(this, "Base de datos inicializada correctamente.", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void nuevoPilotoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new NewDriverForm(service).ShowDialog();
        }

        private void contratarPilotoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new HireDriverForm(service).ShowDialog();
        }

        private void inscribirPilotoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new RegisterDriverRaceForm(service).ShowDialog();
        }

        private void anadirEventoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AddEventForm(service).ShowDialog();
        }

        private void revisarEventoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new ReviewEventForm(service).ShowDialog();
        }

        private void investigarEventoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new InvestigateEventForm(service).ShowDialog();
        }

        private void listadoSancionadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new ListPenalizedDriversForm(service).ShowDialog();
        }
    }
}
