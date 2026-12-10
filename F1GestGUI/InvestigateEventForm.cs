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
    public partial class InvestigateEventForm : F1GestFormBase
    {
        public InvestigateEventForm()
        {
            InitializeComponent();
        }

        public InvestigateEventForm(IF1GestService s) : base(s)
        {
            InitializeComponent();
        }

        private void InvestigateEventForm_Load(object sender, EventArgs e)
        {
            dgvEvents.MultiSelect = false;
            dgvEvents.ReadOnly = true;
            dgvEvents.RowHeadersVisible = false;
            dgvEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvEvents.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            cmbRaces.FormattingEnabled = true;
            cmbRaces.Format += (s, ev) =>
            {
                if (ev.ListItem is Race r)
                    ev.Value = $"{r.Circuit.Name} ({r.Date:dd/MM/yyyy})";
            };

            listParticipants.FormattingEnabled = true;
            listParticipants.Format += (s, ev) =>
            {
                if (ev.ListItem is Participation p)
                    ev.Value = $"{p.Contract.Driver.Code} - {p.Contract.Driver.Name}";
            };

            try
            {
                cmbRaces.DataSource = service.GetAllRaces().ToList();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbRaces_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPendingEvents();
        }

        private void LoadPendingEvents()
        {
            if (!(cmbRaces.SelectedItem is Race selectedRace))
            {
                dgvEvents.DataSource = null;
                listParticipants.DataSource = null;
                return;
            }

            try
            {
                dgvEvents.DataSource = service.GetInvestigatedEventsPendingPenalty(selectedRace).ToList();

                string[] hiddenCols = { "Id", "Race", "Penalty", "InvolvedParticipants", "Investigated" };
                foreach (string col in hiddenCols)
                {
                    if (dgvEvents.Columns[col] != null)
                        dgvEvents.Columns[col].Visible = false;
                }

                if (dgvEvents.Columns["Lap"] != null)
                {
                    dgvEvents.Columns["Lap"].HeaderText = "Vuelta";
                    dgvEvents.Columns["Lap"].DisplayIndex = 0;
                    dgvEvents.Columns["Lap"].Width = 55;
                }

                if (dgvEvents.Columns["TimeStamp"] != null)
                {
                    dgvEvents.Columns["TimeStamp"].HeaderText = "Fecha y hora";
                    dgvEvents.Columns["TimeStamp"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
                    dgvEvents.Columns["TimeStamp"].DisplayIndex = 1;
                    dgvEvents.Columns["TimeStamp"].Width = 130;
                }

                if (dgvEvents.Columns["IncidentType"] != null)
                {
                    dgvEvents.Columns["IncidentType"].HeaderText = "Tipo";
                    dgvEvents.Columns["IncidentType"].DisplayIndex = 2;
                    dgvEvents.Columns["IncidentType"].Width = 105;
                }
                else if (dgvEvents.Columns["Type"] != null)
                {
                    dgvEvents.Columns["Type"].HeaderText = "Tipo";
                    dgvEvents.Columns["Type"].DisplayIndex = 2;
                    dgvEvents.Columns["Type"].Width = 105;
                }

                if (dgvEvents.Columns["Description"] != null)
                {
                    dgvEvents.Columns["Description"].HeaderText = "Descripción";
                    dgvEvents.Columns["Description"].DisplayIndex = 3;
                    dgvEvents.Columns["Description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                UpdateParticipantsList();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvEvents_SelectionChanged(object sender, EventArgs e)
        {
            UpdateParticipantsList();
        }

        private void UpdateParticipantsList()
        {
            if (dgvEvents.CurrentRow?.DataBoundItem is Noted selectedNoted)
                listParticipants.DataSource = selectedNoted.InvolvedParticipants.ToList();
            else
                listParticipants.DataSource = null;
        }

        private void btnNoPenalize_Click(object sender, EventArgs e)
        {
            if (!(dgvEvents.CurrentRow?.DataBoundItem is Noted selectedNoted))
            {
                MessageBox.Show(this, "Seleccione un evento investigado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                service.CloseInvestigationWithoutPenalty(selectedNoted);
                MessageBox.Show(this, "Investigación cerrada sin sanción.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPendingEvents();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPenalize_Click(object sender, EventArgs e)
        {
            if (!(dgvEvents.CurrentRow?.DataBoundItem is Noted selectedNoted))
            {
                MessageBox.Show(this, "Seleccione un evento investigado para sancionar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PenalizeEventForm penalizeForm = new PenalizeEventForm(service, selectedNoted);
            if (penalizeForm.ShowDialog(this) == DialogResult.OK)
            {
                LoadPendingEvents();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}