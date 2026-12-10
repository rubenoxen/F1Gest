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
            tablaEventos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            tablaEventos.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            tablaEventos.Columns.Add("Vuelta", "Vuelta");
            tablaEventos.Columns.Add("FechaHora", "Fecha y hora");
            tablaEventos.Columns.Add("Tipo", "Tipo");
            tablaEventos.Columns.Add("Pilotos", "Pilotos");
            tablaEventos.Columns.Add("Descripcion", "Descripción");

            tablaEventos.Columns["Vuelta"].Width = 55;
            tablaEventos.Columns["FechaHora"].Width = 130;
            tablaEventos.Columns["Tipo"].Width = 105;
            tablaEventos.Columns["Pilotos"].Width = 140;
            tablaEventos.Columns["Descripcion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            comboCarrera.DataSource = service.GetAllRaces();
        }

        private void comboCarrera_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarEventos();
        }

        private void comboCarrera_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Race carrera)
                e.Value = carrera.Circuit.Name + " (" + carrera.Date.ToString("dd/MM/yyyy") + ")";
        }

        private void botonInvestigar_Click(object sender, EventArgs e)
        {
            Revisar(true);
        }

        private void botonNoInvestigar_Click(object sender, EventArgs e)
        {
            Revisar(false);
        }

        private void botonCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CargarEventos()
        {
            tablaEventos.Rows.Clear();
            if (comboCarrera.SelectedItem == null) return;

            Race carrera = (Race)comboCarrera.SelectedItem;
            eventos = new List<Noted>(service.GetNotedPendingReview(carrera));

            foreach (Noted n in eventos)
            {
                string pilotos = string.Join(", ", n.InvolvedParticipants.Select(p => p.Contract.Driver.Code));
                tablaEventos.Rows.Add(n.Lap, n.TimeStamp.ToString("dd/MM/yyyy HH:mm:ss"),
                                      n.IncidentType, pilotos, n.Description);
            }
        }

        private void Revisar(bool investigar)
        {
            if (tablaEventos.CurrentRow == null)
            {
                MessageBox.Show(this, "Selecciona un evento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Noted evento = eventos[tablaEventos.CurrentRow.Index];

            try
            {
                service.ReviewNoted(evento, investigar);
                string mensaje = investigar
                    ? "Evento marcado para investigar."
                    : "Evento revisado sin investigación.";
                MessageBox.Show(this, mensaje, "Revisar evento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarEventos();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}