using System;
using System.Collections.Generic;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class RegisterDriverRaceForm : F1GestFormBase
    {
        public RegisterDriverRaceForm()
        {
            InitializeComponent();
        }

        public RegisterDriverRaceForm(IF1GestService s) : base(s)
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (service == null) return;

            racesComboBox.FormattingEnabled = true;
            racesComboBox.Format += (sender, args) =>
            {
                if (args.ListItem is Race r)
                {
                    args.Value = r.Circuit != null
                        ? r.Circuit.Name + " (" + r.Date.ToString("dd/MM/yyyy") + ")"
                        : r.Date.ToString("dd/MM/yyyy");
                }
            };

            registeredListBox.FormattingEnabled = true;
            availableListBox.FormattingEnabled = true;
            registeredListBox.Format += FormatDriver;
            availableListBox.Format += FormatDriver;

            LoadData();
        }

        private void FormatDriver(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Driver d)
                e.Value = d.Code + " - " + d.Name;
        }

        public void LoadData()
        {
            try
            {
                IList<Race> races = service.GetUpcomingRaces();
                racesComboBox.SelectedIndexChanged -= racesComboBox_SelectedIndexChanged;
                racesComboBox.DataSource = null;
                racesComboBox.DataSource = races;
                racesComboBox.SelectedIndex = races.Count > 0 ? 0 : -1;
                racesComboBox.SelectedIndexChanged += racesComboBox_SelectedIndexChanged;

                LoadDrivers();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDrivers()
        {
            Race race = racesComboBox.SelectedItem as Race;
            if (race == null)
            {
                registeredListBox.DataSource = null;
                availableListBox.DataSource = null;
                return;
            }

            try
            {
                registeredListBox.DataSource = null;
                registeredListBox.DataSource = service.GetRegisteredDrivers(race);
                registeredListBox.ClearSelected();

                availableListBox.DataSource = null;
                availableListBox.DataSource = service.GetDriversAvailableForRace(race);
                availableListBox.ClearSelected();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void racesComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDrivers();
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            Race race = racesComboBox.SelectedItem as Race;
            Driver driver = availableListBox.SelectedItem as Driver;

            if (race == null || driver == null)
            {
                MessageBox.Show(this, "Selecciona una carrera y un piloto disponible.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                service.RegisterDriverInRace(race, driver);
                LoadDrivers();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void unregisterButton_Click(object sender, EventArgs e)
        {
            Race race = racesComboBox.SelectedItem as Race;
            Driver driver = registeredListBox.SelectedItem as Driver;

            if (race == null || driver == null)
            {
                MessageBox.Show(this, "Selecciona una carrera y un piloto inscrito.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                service.UnregisterDriverFromRace(race, driver);
                LoadDrivers();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
