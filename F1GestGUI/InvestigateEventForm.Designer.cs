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
            this.dgvEvents.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEvents_CellContentClick);
            this.dgvEvents.SelectionChanged += new System.EventHandler(this.dgvEvents_SelectionChanged);
            // 
            // listParticipants
            // 
            this.listParticipants.FormattingEnabled = true;
            this.listParticipants.Location = new System.Drawing.Point(464, 123);
            this.listParticipants.Name = "listParticipants";
            this.listParticipants.Size = new System.Drawing.Size(299, 160);
            this.listParticipants.TabIndex = 2;
            this.listParticipants.SelectedIndexChanged += new System.EventHandler(this.listParticipants_SelectedIndexChanged);
            // 
            // btnNoPenalize
            // 
            this.btnNoPenalize.Location = new System.Drawing.Point(405, 308);
            this.btnNoPenalize.Name = "btnNoPenalize";
            this.btnNoPenalize.Size = new System.Drawing.Size(101, 23);
            this.btnNoPenalize.TabIndex = 3;
            this.btnNoPenalize.Text = "No sancionar";
            this.btnNoPenalize.UseVisualStyleBackColor = true;
            this.btnNoPenalize.Click += new System.EventHandler(this.btnNoPenalize_Click);
            // 
            // btnPenalize
            // 
            this.btnPenalize.Location = new System.Drawing.Point(512, 308);
            this.btnPenalize.Name = "btnPenalize";
            this.btnPenalize.Size = new System.Drawing.Size(101, 23);
            this.btnPenalize.TabIndex = 4;
            this.btnPenalize.Text = "Sancionar";
            this.btnPenalize.UseVisualStyleBackColor = true;
            this.btnPenalize.Click += new System.EventHandler(this.btnPenalize_Click);
            // 
            // InvestigateEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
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

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbRaces;
        private System.Windows.Forms.DataGridView dgvEvents;
        private System.Windows.Forms.ListBox listParticipants;
        private System.Windows.Forms.Button btnNoPenalize;
        private System.Windows.Forms.Button btnPenalize;
    }
}
