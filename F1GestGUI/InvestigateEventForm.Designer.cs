namespace F1GestGUI
{
    partial class InvestigateEventForm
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
            this.cmbRaces = new System.Windows.Forms.ComboBox();
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            this.listParticipants = new System.Windows.Forms.ListBox();
            this.btnNoPenalize = new System.Windows.Forms.Button();
            this.btnPenalize = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblCarrera = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbRaces
            // 
            this.cmbRaces.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRaces.FormattingEnabled = true;
            this.cmbRaces.Location = new System.Drawing.Point(42, 62);
            this.cmbRaces.Name = "cmbRaces";
            this.cmbRaces.Size = new System.Drawing.Size(255, 21);
            this.cmbRaces.TabIndex = 0;
            this.cmbRaces.SelectedIndexChanged += new System.EventHandler(this.cmbRaces_SelectedIndexChanged);
            // 
            // dgvEvents
            // 
            this.dgvEvents.AllowUserToAddRows = false;
            this.dgvEvents.AllowUserToDeleteRows = false;
            this.dgvEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvents.Location = new System.Drawing.Point(42, 120);
            this.dgvEvents.Name = "dgvEvents";
            this.dgvEvents.ReadOnly = true;
            this.dgvEvents.Size = new System.Drawing.Size(416, 163);
            this.dgvEvents.TabIndex = 1;
            this.dgvEvents.SelectionChanged += new System.EventHandler(this.dgvEvents_SelectionChanged);
            // 
            // listParticipants
            // 
            this.listParticipants.FormattingEnabled = true;
            this.listParticipants.Location = new System.Drawing.Point(464, 123);
            this.listParticipants.Name = "listParticipants";
            this.listParticipants.Size = new System.Drawing.Size(299, 160);
            this.listParticipants.TabIndex = 2;
            // 
            // btnNoPenalize
            // 
            this.btnNoPenalize.Location = new System.Drawing.Point(555, 308);
            this.btnNoPenalize.Name = "btnNoPenalize";
            this.btnNoPenalize.Size = new System.Drawing.Size(101, 23);
            this.btnNoPenalize.TabIndex = 3;
            this.btnNoPenalize.Text = "No sancionar";
            this.btnNoPenalize.UseVisualStyleBackColor = true;
            this.btnNoPenalize.Click += new System.EventHandler(this.btnNoPenalize_Click);
            // 
            // btnPenalize
            // 
            this.btnPenalize.Location = new System.Drawing.Point(662, 308);
            this.btnPenalize.Name = "btnPenalize";
            this.btnPenalize.Size = new System.Drawing.Size(101, 23);
            this.btnPenalize.TabIndex = 4;
            this.btnPenalize.Text = "Sancionar";
            this.btnPenalize.UseVisualStyleBackColor = true;
            this.btnPenalize.Click += new System.EventHandler(this.btnPenalize_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Eventos bajo investigación:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(461, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Pilotos implicados:";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(42, 308);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Cerrar";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblCarrera
            // 
            this.lblCarrera.AutoSize = true;
            this.lblCarrera.Location = new System.Drawing.Point(42, 43);
            this.lblCarrera.Name = "lblCarrera";
            this.lblCarrera.Size = new System.Drawing.Size(44, 13);
            this.lblCarrera.TabIndex = 9;
            this.lblCarrera.Text = "Carrera:";
            // 
            // InvestigateEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(787, 351);
            this.Controls.Add(this.lblCarrera);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnPenalize);
            this.Controls.Add(this.btnNoPenalize);
            this.Controls.Add(this.listParticipants);
            this.Controls.Add(this.dgvEvents);
            this.Controls.Add(this.cmbRaces);
            this.Name = "InvestigateEventForm";
            this.Text = "Investigar evento";
            this.Load += new System.EventHandler(this.InvestigateEventForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbRaces;
        private System.Windows.Forms.DataGridView dgvEvents;
        private System.Windows.Forms.ListBox listParticipants;
        private System.Windows.Forms.Button btnNoPenalize;
        private System.Windows.Forms.Button btnPenalize;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblCarrera;
    }
}
