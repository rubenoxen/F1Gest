using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class ReviewEventForm : F1GestFormBase
    {
        private List<Noted> eventos = new List<Noted>();

        public ReviewEventForm()
        {
            InitializeComponent();
        }

        public ReviewEventForm(IF1GestService s) : base(s)
        {
            InitializeComponent();
        }

        private void ReviewEventForm_Load(object sender, EventArgs e)
        {
            tablaEventos.Columns.Add("Instante", "Instante");
            tablaEventos.Columns.Add("Vuelta", "Vuelta");
            tablaEventos.Columns.Add("Tipo", "Tipo");
            tablaEventos.Columns.Add("Descripcion", "Descripción");
            tablaEventos.Columns.Add("Pilotos", "Pilotos");

            comboCarrera.DataSource = service.GetAllRaces();
        }

        private void comboCarrera_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarEventos();
        }

        private void comboCarrera_Format(object sender, ListControlConvertEventArgs e)
        {
            Race carrera = (Race)e.ListItem;
            e.Value = carrera.Circuit.Name + " - " + carrera.Date.ToShortDateString();
        }

        private void botonInvestigar_Click(object sender, EventArgs e)
        {
            Revisar(true);
        }

        private void botonNoInvestigar_Click(object sender, EventArgs e)
        {
            Revisar(false);
        }

        private void CargarEventos()
        {
            tablaEventos.Rows.Clear();
            if (comboCarrera.SelectedItem == null) return;

            Race carrera = (Race)comboCarrera.SelectedItem;
            eventos = new List<Noted>(service.GetNotedPendingReview(carrera));

            foreach (Noted n in eventos)
            {
                string pilotos = "";
                foreach (Participation p in n.InvolvedParticipants)
                {
                    pilotos += p.Contract.Driver.Code + " ";
                }
                tablaEventos.Rows.Add(n.TimeStamp, n.Lap, n.IncidentType, n.Description, pilotos);
            }
        }

        private void Revisar(bool investigar)
        {
            if (tablaEventos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un evento");
                return;
            }

            Noted evento = eventos[tablaEventos.CurrentRow.Index];

            try
            {
                service.ReviewNoted(evento, investigar);
                MessageBox.Show("Evento revisado");
                CargarEventos();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
