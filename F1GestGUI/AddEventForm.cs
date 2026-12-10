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
    public partial class AddEventForm : F1GestFormBase
    {
        public AddEventForm()
        {
            InitializeComponent();
        }

        public AddEventForm(IF1GestService s) : base(s)
        {
            InitializeComponent();
        }

        private void AddEventForm_Load(object sender, EventArgs e)
        {
            comboTipo.DataSource = Enum.GetValues(typeof(IncidentType));
            fechaEvento.Value = DateTime.Now;
            comboCarrera.DataSource = service.GetAllRaces();
        }

        private void comboCarrera_SelectedIndexChanged(object sender, EventArgs e)
        {
            listaPilotos.Items.Clear();
            if (comboCarrera.SelectedItem == null) return;

            Race carrera = (Race)comboCarrera.SelectedItem;
            numeroVuelta.Maximum = carrera.Laps;

            foreach (Participation p in service.GetParticipationsOfRace(carrera))
            {
                listaPilotos.Items.Add(p);
            }
        }

        private void comboCarrera_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Race carrera)
                e.Value = carrera.Circuit.Name + " (" + carrera.Date.ToString("dd/MM/yyyy") + ")";
        }

        private void listaPilotos_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Participation p)
                e.Value = p.Contract.Driver.Code + " - " + p.Contract.Driver.Name;
        }

        private void botonAñadir_Click(object sender, EventArgs e)
        {
            if (comboCarrera.SelectedItem == null)
            {
                MessageBox.Show(this, "Selecciona una carrera.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Race carrera = (Race)comboCarrera.SelectedItem;

            List<Participation> pilotos = new List<Participation>();
            foreach (Participation p in listaPilotos.CheckedItems)
            {
                pilotos.Add(p);
            }

            try
            {
                service.AddEvent(carrera, pilotos, fechaEvento.Value, textoDescripcion.Text,
                                 (int)numeroVuelta.Value, (IncidentType)comboTipo.SelectedItem);
                MessageBox.Show(this, "Evento guardado.", "Añadir evento", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textoDescripcion.Clear();
                numeroVuelta.Value = 0;
                fechaEvento.Value = DateTime.Now;
                for (int i = 0; i < listaPilotos.Items.Count; i++)
                {
                    listaPilotos.SetItemChecked(i, false);
                }
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void botonCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}