namespace F1GestGUI
{
    partial class PenalizeEventForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelRaceInfo = new System.Windows.Forms.Label();
            this.labelEventInfo = new System.Windows.Forms.Label();
            this.cmbPenaltyType = new System.Windows.Forms.ComboBox();
            this.cmbParticipant = new System.Windows.Forms.ComboBox();
            this.cmbApplication = new System.Windows.Forms.ComboBox();
            this.checkServeDuringRace = new System.Windows.Forms.CheckBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelRaceInfo
            // 
            this.labelRaceInfo.AutoSize = true;
            this.labelRaceInfo.Location = new System.Drawing.Point(49, 57);
            this.labelRaceInfo.Name = "labelRaceInfo";
            this.labelRaceInfo.Size = new System.Drawing.Size(35, 13);
            this.labelRaceInfo.TabIndex = 0;
            this.labelRaceInfo.Text = "label1";
            // 
            // labelEventInfo
            // 
            this.labelEventInfo.AutoSize = true;
            this.labelEventInfo.Location = new System.Drawing.Point(49, 84);
            this.labelEventInfo.Name = "labelEventInfo";
            this.labelEventInfo.Size = new System.Drawing.Size(35, 13);
            this.labelEventInfo.TabIndex = 1;
            this.labelEventInfo.Text = "label2";
            this.labelEventInfo.Click += new System.EventHandler(this.label2_Click);
            // 
            // cmbPenaltyType
            // 
            this.cmbPenaltyType.FormattingEnabled = true;
            this.cmbPenaltyType.Location = new System.Drawing.Point(52, 243);
            this.cmbPenaltyType.Name = "cmbPenaltyType";
            this.cmbPenaltyType.Size = new System.Drawing.Size(121, 21);
            this.cmbPenaltyType.TabIndex = 2;
            this.cmbPenaltyType.SelectedIndexChanged += new System.EventHandler(this.cmbPenaltyType_SelectedIndexChanged);
            // 
            // cmbParticipant
            // 
            this.cmbParticipant.FormattingEnabled = true;
            this.cmbParticipant.Location = new System.Drawing.Point(52, 205);
            this.cmbParticipant.Name = "cmbParticipant";
            this.cmbParticipant.Size = new System.Drawing.Size(121, 21);
            this.cmbParticipant.TabIndex = 3;
            // 
            // cmbApplication
            // 
            this.cmbApplication.FormattingEnabled = true;
            this.cmbApplication.Location = new System.Drawing.Point(52, 284);
            this.cmbApplication.Name = "cmbApplication";
            this.cmbApplication.Size = new System.Drawing.Size(121, 21);
            this.cmbApplication.TabIndex = 4;
            // 
            // checkServeDuringRace
            // 
            this.checkServeDuringRace.AutoSize = true;
            this.checkServeDuringRace.Location = new System.Drawing.Point(52, 327);
            this.checkServeDuringRace.Name = "checkServeDuringRace";
            this.checkServeDuringRace.Size = new System.Drawing.Size(155, 17);
            this.checkServeDuringRace.TabIndex = 5;
            this.checkServeDuringRace.Text = "Cumplido durante la carrera";
            this.checkServeDuringRace.UseVisualStyleBackColor = true;
            this.checkServeDuringRace.CheckedChanged += new System.EventHandler(this.checkServeDuringRace_CheckedChanged);
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(157, 382);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 6;
            this.btnApply.Text = "Aplicar castigo";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(52, 382);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.button2_Click);
            // 
            // PenalizeEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1118, 771);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.checkServeDuringRace);
            this.Controls.Add(this.cmbApplication);
            this.Controls.Add(this.cmbParticipant);
            this.Controls.Add(this.cmbPenaltyType);
            this.Controls.Add(this.labelEventInfo);
            this.Controls.Add(this.labelRaceInfo);
            this.Name = "PenalizeEventForm";
            this.Text = "Penalizar evento";
            this.Load += new System.EventHandler(this.PenalizeEventForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelRaceInfo;
        private System.Windows.Forms.Label labelEventInfo;
        private System.Windows.Forms.ComboBox cmbPenaltyType;
        private System.Windows.Forms.ComboBox cmbParticipant;
        private System.Windows.Forms.ComboBox cmbApplication;
        private System.Windows.Forms.CheckBox checkServeDuringRace;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnCancel;
    }
}
