using System;
using System.ComponentModel;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class ListPenalizedDriversForm : F1GestFormBase
    {
        public ListPenalizedDriversForm()
        {
            InitializeComponent();
        }

        public ListPenalizedDriversForm(IF1GestService s) : base(s)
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

            LoadData();
        }

        public void LoadData()
        {
            try
            {
                racesComboBox.SelectedIndexChanged -= racesComboBox_SelectedIndexChanged;
                racesComboBox.DataSource = null;
                racesComboBox.DataSource = service.GetAllRaces();
                racesComboBox.SelectedIndex = -1;
                racesComboBox.ResetText();
                racesComboBox.SelectedIndexChanged += racesComboBox_SelectedIndexChanged;

                penaltiesBindingSource.DataSource = null;
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void racesComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Race race = racesComboBox.SelectedItem as Race;
            if (race == null)
            {
                penaltiesBindingSource.DataSource = null;
                return;
            }

            try
            {
                BindingList<object> bindinglist = new BindingList<object>();
                foreach (Penalty p in service.GetPenalizedEvents(race))
                {
                    bindinglist.Add(new
                    {
                        ds_Lap = p.NotedEvent.Lap,
                        ds_TimeStamp = p.NotedEvent.TimeStamp.ToString("dd/MM/yyyy HH:mm:ss"),
                        ds_DriverCode = p.Participation.Contract.Driver.Code,
                        ds_Description = p.NotedEvent.Description,
                        ds_Application = p.Application.ToString(),
                        ds_Type = p.Type.ToString(),
                        ds_Served = p.ServedDuringRace ? "Sí" : "No"
                    });
                }

                penaltiesBindingSource.DataSource = null;
                if (bindinglist.Count > 0)
                    penaltiesBindingSource.DataSource = bindinglist;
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
