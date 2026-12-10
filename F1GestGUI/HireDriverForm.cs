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
    public partial class HireDriverForm : F1GestFormBase
    {
        private IList<Team> teams;
        private IList<Driver> drivers;

        public HireDriverForm()
        {
            InitializeComponent();
        }

        public HireDriverForm(IF1GestService s) : base(s)
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            teams = service.GetAllTeams();
            teamComboBox.Items.Clear();
            foreach (Team t in teams)
                teamComboBox.Items.Add(t.Name);
            teamComboBox.SelectedIndex = -1;

            LoadDrivers();

            roleComboBox.Items.Clear();
            foreach (DriverRole r in Enum.GetValues(typeof(DriverRole)))
                roleComboBox.Items.Add(r);
            roleComboBox.SelectedIndex = -1;

            startDateTimePicker.Value = DateTime.Today;
            endDateTimePicker.Value = DateTime.Today.AddYears(1);
        }

        private void LoadDrivers()
        {
            drivers = service.GetDriversWithoutTeamToday();
            driverComboBox.Items.Clear();
            foreach (Driver d in drivers)
                driverComboBox.Items.Add(d.Code + " - " + d.Name);
            driverComboBox.SelectedIndex = -1;
        }

        private void newDriverButton_Click(object sender, EventArgs e)
        {
            NewDriverForm form = new NewDriverForm(service);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadDrivers();
            }
        }

        private void hireButton_Click(object sender, EventArgs e)
        {
            if (teamComboBox.SelectedIndex == -1 || driverComboBox.SelectedIndex == -1 || roleComboBox.SelectedIndex == -1)
            {
                MessageBox.Show(this, "Debes seleccionar un equipo, un piloto y un rol.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Team team = teams[teamComboBox.SelectedIndex];
                Driver driver = drivers[driverComboBox.SelectedIndex];
                DriverRole role = (DriverRole)roleComboBox.SelectedItem;
                DateTime start = startDateTimePicker.Value.Date;
                DateTime end = endDateTimePicker.Value.Date;

                service.HireDriver(driver, team, start, end, role);

                MessageBox.Show(this, "Piloto contratado correctamente.", "Contratar piloto",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                teamComboBox.SelectedIndex = -1;
                roleComboBox.SelectedIndex = -1;
                startDateTimePicker.Value = DateTime.Today;
                endDateTimePicker.Value = DateTime.Today.AddYears(1);
                LoadDrivers();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
