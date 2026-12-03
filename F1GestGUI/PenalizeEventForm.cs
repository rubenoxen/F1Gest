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
    public partial class PenalizeEventForm : F1GestFormBase
    {
        protected Noted noted;

        public PenalizeEventForm()
        {
            InitializeComponent();
        }

        public PenalizeEventForm(IF1GestService s) : base(s)
        {
            InitializeComponent();
        }

        public PenalizeEventForm(IF1GestService s, Noted noted) : base(s)
        {
            this.noted = noted;
            InitializeComponent();
        }

        private void PenalizeEventForm_Load(object sender, EventArgs e)
        {
            cmbParticipant.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPenaltyType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbApplication.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbParticipant.FormattingEnabled = true;
            cmbParticipant.Format += (s, ev) =>
            {
                if (ev.ListItem is Participation p)
                    ev.Value = $"{p.Contract.Driver.Code} - {p.Contract.Driver.Name} ({p.Contract.Team.Name})";
            };

            try
            {
                Noted details = service.GetInvestigatedEventDetails(noted);

                labelRaceInfo.Text = $"Carrera: {details.Race.Circuit.Name} ({details.Race.Date:dd/MM/yyyy})";
                labelEventInfo.Text = $"Vuelta {details.Lap} [{details.TimeStamp:HH:mm:ss}] - {details.Description}";

                cmbParticipant.DataSource = details.InvolvedParticipants.ToList();

                cmbPenaltyType.DataSource = Enum.GetValues(typeof(PenaltyType))
                    .Cast<PenaltyType>()
                    .Where(t => t != PenaltyType.NoFurtherAction)
                    .ToList();

                cmbApplication.DataSource = Enum.GetValues(typeof(PenaltyApplication))
                    .Cast<PenaltyApplication>()
                    .Where(a => a != PenaltyApplication.None)
                    .ToList();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (!(cmbParticipant.SelectedItem is Participation selectedParticipation))
            {
                MessageBox.Show(this, "Seleccione un piloto implicado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PenaltyType selectedType = (PenaltyType)cmbPenaltyType.SelectedItem;
            PenaltyApplication selectedApp = (PenaltyApplication)cmbApplication.SelectedItem;
            bool servedDuringRace = checkServeDuringRace.Checked;

            try
            {
                service.PenalizeEvent(noted, selectedParticipation, selectedType, selectedApp, servedDuringRace);
                MessageBox.Show(this, "Castigo aplicado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void checkServeDuringRace_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void cmbPenaltyType_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}