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
            this.lblRaceInfo = new System.Windows.Forms.Label();
            this.lblEventInfo = new System.Windows.Forms.Label();
            this.cmbPenaltyType = new System.Windows.Forms.ComboBox();
            this.cmbParticipant = new System.Windows.Forms.ComboBox();
            this.cmbApplication = new System.Windows.Forms.ComboBox();
            this.checkServeDuringRace = new System.Windows.Forms.CheckBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblRaceInfo
            // 
            this.lblRaceInfo.AutoSize = true;
            this.lblRaceInfo.Location = new System.Drawing.Point(25, 29);
            this.lblRaceInfo.Name = "lblRaceInfo";
            this.lblRaceInfo.Size = new System.Drawing.Size(35, 13);
            this.lblRaceInfo.TabIndex = 0;
            this.lblRaceInfo.Text = "label1";
            // 
            // lblEventInfo
            // 
            this.lblEventInfo.AutoSize = true;
            this.lblEventInfo.Location = new System.Drawing.Point(25, 51);
            this.lblEventInfo.Name = "lblEventInfo";
            this.lblEventInfo.Size = new System.Drawing.Size(35, 13);
            this.lblEventInfo.TabIndex = 1;
            this.lblEventInfo.Text = "label2";
            // 
            // cmbPenaltyType
            // 
            this.cmbPenaltyType.FormattingEnabled = true;
            this.cmbPenaltyType.Location = new System.Drawing.Point(127, 120);
            this.cmbPenaltyType.Name = "cmbPenaltyType";
            this.cmbPenaltyType.Size = new System.Drawing.Size(320, 21);
            this.cmbPenaltyType.TabIndex = 2;
            // 
            // cmbParticipant
            // 
            this.cmbParticipant.FormattingEnabled = true;
            this.cmbParticipant.Location = new System.Drawing.Point(127, 93);
            this.cmbParticipant.Name = "cmbParticipant";
            this.cmbParticipant.Size = new System.Drawing.Size(320, 21);
            this.cmbParticipant.TabIndex = 3;
            // 
            // cmbApplication
            // 
            this.cmbApplication.FormattingEnabled = true;
            this.cmbApplication.Location = new System.Drawing.Point(127, 147);
            this.cmbApplication.Name = "cmbApplication";
            this.cmbApplication.Size = new System.Drawing.Size(320, 21);
            this.cmbApplication.TabIndex = 4;
            // 
            // checkServeDuringRace
            // 
            this.checkServeDuringRace.AutoSize = true;
            this.checkServeDuringRace.Location = new System.Drawing.Point(127, 174);
            this.checkServeDuringRace.Name = "checkServeDuringRace";
            this.checkServeDuringRace.Size = new System.Drawing.Size(155, 17);
            this.checkServeDuringRace.TabIndex = 5;
            this.checkServeDuringRace.Text = "Cumplido durante la carrera";
            this.checkServeDuringRace.UseVisualStyleBackColor = true;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(327, 215);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(120, 23);
            this.btnApply.TabIndex = 6;
            this.btnApply.Text = "Aplicar castigo";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(231, 215);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 23);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.button2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Piloto Implicado:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Tipo de Sanción:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Aplicación:";
            // 
            // PenalizeEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 305);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.checkServeDuringRace);
            this.Controls.Add(this.cmbApplication);
            this.Controls.Add(this.cmbParticipant);
            this.Controls.Add(this.cmbPenaltyType);
            this.Controls.Add(this.lblEventInfo);
            this.Controls.Add(this.lblRaceInfo);
            this.Name = "PenalizeEventForm";
            this.Text = "Penalizar Evento";
            this.Load += new System.EventHandler(this.PenalizeEventForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRaceInfo;
        private System.Windows.Forms.Label lblEventInfo;
        private System.Windows.Forms.ComboBox cmbPenaltyType;
        private System.Windows.Forms.ComboBox cmbParticipant;
        private System.Windows.Forms.ComboBox cmbApplication;
        private System.Windows.Forms.CheckBox checkServeDuringRace;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}
