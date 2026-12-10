namespace F1GestGUI
{
    partial class ListPenalizedDriversForm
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
            this.components = new System.ComponentModel.Container();
            this.raceLabel = new System.Windows.Forms.Label();
            this.racesComboBox = new System.Windows.Forms.ComboBox();
            this.penaltiesDataGridView = new System.Windows.Forms.DataGridView();
            this.lapColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeStampColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.driverCodeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicationColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.servedColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.penaltiesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.closeButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.penaltiesDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.penaltiesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // raceLabel
            // 
            this.raceLabel.AutoSize = true;
            this.raceLabel.Location = new System.Drawing.Point(24, 24);
            this.raceLabel.Name = "raceLabel";
            this.raceLabel.Size = new System.Drawing.Size(44, 13);
            this.raceLabel.TabIndex = 0;
            this.raceLabel.Text = "Carrera:";
            // 
            // racesComboBox
            // 
            this.racesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.racesComboBox.FormattingEnabled = true;
            this.racesComboBox.Location = new System.Drawing.Point(82, 21);
            this.racesComboBox.Name = "racesComboBox";
            this.racesComboBox.Size = new System.Drawing.Size(300, 21);
            this.racesComboBox.TabIndex = 1;
            this.racesComboBox.SelectedIndexChanged += new System.EventHandler(this.racesComboBox_SelectedIndexChanged);
            // 
            // penaltiesDataGridView
            // 
            this.penaltiesDataGridView.AllowUserToAddRows = false;
            this.penaltiesDataGridView.AllowUserToDeleteRows = false;
            this.penaltiesDataGridView.AllowUserToResizeRows = false;
            this.penaltiesDataGridView.AutoGenerateColumns = false;
            this.penaltiesDataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.penaltiesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.penaltiesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.lapColumn,
            this.timeStampColumn,
            this.driverCodeColumn,
            this.descriptionColumn,
            this.applicationColumn,
            this.typeColumn,
            this.servedColumn});
            this.penaltiesDataGridView.DataSource = this.penaltiesBindingSource;
            this.penaltiesDataGridView.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.penaltiesDataGridView.Location = new System.Drawing.Point(24, 60);
            this.penaltiesDataGridView.MultiSelect = false;
            this.penaltiesDataGridView.Name = "penaltiesDataGridView";
            this.penaltiesDataGridView.ReadOnly = true;
            this.penaltiesDataGridView.RowHeadersVisible = false;
            this.penaltiesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.penaltiesDataGridView.Size = new System.Drawing.Size(792, 330);
            this.penaltiesDataGridView.TabIndex = 2;
            // 
            // lapColumn
            // 
            this.lapColumn.DataPropertyName = "ds_Lap";
            this.lapColumn.HeaderText = "Vuelta";
            this.lapColumn.Name = "lapColumn";
            this.lapColumn.ReadOnly = true;
            this.lapColumn.Width = 55;
            // 
            // timeStampColumn
            // 
            this.timeStampColumn.DataPropertyName = "ds_TimeStamp";
            this.timeStampColumn.HeaderText = "Fecha y hora";
            this.timeStampColumn.Name = "timeStampColumn";
            this.timeStampColumn.ReadOnly = true;
            this.timeStampColumn.Width = 130;
            // 
            // driverCodeColumn
            // 
            this.driverCodeColumn.DataPropertyName = "ds_DriverCode";
            this.driverCodeColumn.HeaderText = "Piloto";
            this.driverCodeColumn.Name = "driverCodeColumn";
            this.driverCodeColumn.ReadOnly = true;
            this.driverCodeColumn.Width = 65;
            // 
            // descriptionColumn
            // 
            this.descriptionColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.descriptionColumn.DataPropertyName = "ds_Description";
            this.descriptionColumn.HeaderText = "Descripción";
            this.descriptionColumn.Name = "descriptionColumn";
            this.descriptionColumn.ReadOnly = true;
            // 
            // applicationColumn
            // 
            this.applicationColumn.DataPropertyName = "ds_Application";
            this.applicationColumn.HeaderText = "Aplicación";
            this.applicationColumn.Name = "applicationColumn";
            this.applicationColumn.ReadOnly = true;
            this.applicationColumn.Width = 85;
            // 
            // typeColumn
            // 
            this.typeColumn.DataPropertyName = "ds_Type";
            this.typeColumn.HeaderText = "Sanción";
            this.typeColumn.Name = "typeColumn";
            this.typeColumn.ReadOnly = true;
            this.typeColumn.Width = 120;
            // 
            // servedColumn
            // 
            this.servedColumn.DataPropertyName = "ds_Served";
            this.servedColumn.HeaderText = "Cumplida";
            this.servedColumn.Name = "servedColumn";
            this.servedColumn.ReadOnly = true;
            this.servedColumn.Width = 70;
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(730, 404);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(86, 26);
            this.closeButton.TabIndex = 3;
            this.closeButton.Text = "Cerrar";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // ListPenalizedDriversForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(840, 450);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.penaltiesDataGridView);
            this.Controls.Add(this.racesComboBox);
            this.Controls.Add(this.raceLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ListPenalizedDriversForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Listado de pilotos sancionados";
            ((System.ComponentModel.ISupportInitialize)(this.penaltiesDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.penaltiesBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label raceLabel;
        private System.Windows.Forms.ComboBox racesComboBox;
        private System.Windows.Forms.DataGridView penaltiesDataGridView;
        private System.Windows.Forms.BindingSource penaltiesBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn lapColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn timeStampColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn driverCodeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn typeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn servedColumn;
        private System.Windows.Forms.Button closeButton;
    }
}
