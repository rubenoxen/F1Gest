namespace F1GestGUI
{
    partial class RegisterDriverRaceForm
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
            this.raceLabel = new System.Windows.Forms.Label();
            this.racesComboBox = new System.Windows.Forms.ComboBox();
            this.availableLabel = new System.Windows.Forms.Label();
            this.registeredLabel = new System.Windows.Forms.Label();
            this.availableListBox = new System.Windows.Forms.ListBox();
            this.registeredListBox = new System.Windows.Forms.ListBox();
            this.registerButton = new System.Windows.Forms.Button();
            this.unregisterButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // raceLabel
            // 
            this.raceLabel.AutoSize = true;
            this.raceLabel.Location = new System.Drawing.Point(28, 28);
            this.raceLabel.Name = "raceLabel";
            this.raceLabel.Size = new System.Drawing.Size(44, 13);
            this.raceLabel.TabIndex = 0;
            this.raceLabel.Text = "Carrera:";
            // 
            // racesComboBox
            // 
            this.racesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.racesComboBox.FormattingEnabled = true;
            this.racesComboBox.Location = new System.Drawing.Point(86, 25);
            this.racesComboBox.Name = "racesComboBox";
            this.racesComboBox.Size = new System.Drawing.Size(296, 21);
            this.racesComboBox.TabIndex = 1;
            this.racesComboBox.SelectedIndexChanged += new System.EventHandler(this.racesComboBox_SelectedIndexChanged);
            // 
            // availableLabel
            // 
            this.availableLabel.AutoSize = true;
            this.availableLabel.Location = new System.Drawing.Point(28, 68);
            this.availableLabel.Name = "availableLabel";
            this.availableLabel.Size = new System.Drawing.Size(99, 13);
            this.availableLabel.TabIndex = 2;
            this.availableLabel.Text = "Pilotos disponibles:";
            // 
            // registeredLabel
            // 
            this.registeredLabel.AutoSize = true;
            this.registeredLabel.Location = new System.Drawing.Point(398, 68);
            this.registeredLabel.Name = "registeredLabel";
            this.registeredLabel.Size = new System.Drawing.Size(83, 13);
            this.registeredLabel.TabIndex = 3;
            this.registeredLabel.Text = "Pilotos inscritos:";
            // 
            // availableListBox
            // 
            this.availableListBox.FormattingEnabled = true;
            this.availableListBox.Location = new System.Drawing.Point(28, 88);
            this.availableListBox.Name = "availableListBox";
            this.availableListBox.Size = new System.Drawing.Size(230, 238);
            this.availableListBox.TabIndex = 4;
            // 
            // registeredListBox
            // 
            this.registeredListBox.FormattingEnabled = true;
            this.registeredListBox.Location = new System.Drawing.Point(398, 88);
            this.registeredListBox.Name = "registeredListBox";
            this.registeredListBox.Size = new System.Drawing.Size(230, 238);
            this.registeredListBox.TabIndex = 5;
            // 
            // registerButton
            // 
            this.registerButton.Location = new System.Drawing.Point(274, 155);
            this.registerButton.Name = "registerButton";
            this.registerButton.Size = new System.Drawing.Size(108, 28);
            this.registerButton.TabIndex = 6;
            this.registerButton.Text = "Inscribir >>";
            this.registerButton.UseVisualStyleBackColor = true;
            this.registerButton.Click += new System.EventHandler(this.registerButton_Click);
            // 
            // unregisterButton
            // 
            this.unregisterButton.Location = new System.Drawing.Point(274, 200);
            this.unregisterButton.Name = "unregisterButton";
            this.unregisterButton.Size = new System.Drawing.Size(108, 28);
            this.unregisterButton.TabIndex = 7;
            this.unregisterButton.Text = "<< Desinscribir";
            this.unregisterButton.UseVisualStyleBackColor = true;
            this.unregisterButton.Click += new System.EventHandler(this.unregisterButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(542, 344);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(86, 26);
            this.closeButton.TabIndex = 8;
            this.closeButton.Text = "Cerrar";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // RegisterDriverRaceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(656, 390);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.unregisterButton);
            this.Controls.Add(this.registerButton);
            this.Controls.Add(this.registeredListBox);
            this.Controls.Add(this.availableListBox);
            this.Controls.Add(this.registeredLabel);
            this.Controls.Add(this.availableLabel);
            this.Controls.Add(this.racesComboBox);
            this.Controls.Add(this.raceLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegisterDriverRaceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Inscribir piloto en carrera";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label raceLabel;
        private System.Windows.Forms.ComboBox racesComboBox;
        private System.Windows.Forms.Label availableLabel;
        private System.Windows.Forms.Label registeredLabel;
        private System.Windows.Forms.ListBox availableListBox;
        private System.Windows.Forms.ListBox registeredListBox;
        private System.Windows.Forms.Button registerButton;
        private System.Windows.Forms.Button unregisterButton;
        private System.Windows.Forms.Button closeButton;
    }
}
