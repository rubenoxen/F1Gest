namespace F1GestGUI
{
    partial class ReviewEventForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.comboCarrera = new System.Windows.Forms.ComboBox();
            this.tablaEventos = new System.Windows.Forms.DataGridView();
            this.botonInvestigar = new System.Windows.Forms.Button();
            this.botonNoInvestigar = new System.Windows.Forms.Button();
            this.botonCerrar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tablaEventos)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(87, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Carrera:";
            // 
            // comboCarrera
            // 
            this.comboCarrera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCarrera.FormattingEnabled = true;
            this.comboCarrera.Location = new System.Drawing.Point(314, 79);
            this.comboCarrera.Name = "comboCarrera";
            this.comboCarrera.Size = new System.Drawing.Size(295, 33);
            this.comboCarrera.TabIndex = 1;
            this.comboCarrera.SelectedIndexChanged += new System.EventHandler(this.comboCarrera_SelectedIndexChanged);
            this.comboCarrera.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.comboCarrera_Format);
            // 
            // tablaEventos
            // 
            this.tablaEventos.AllowUserToAddRows = false;
            this.tablaEventos.AllowUserToDeleteRows = false;
            this.tablaEventos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaEventos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tablaEventos.Location = new System.Drawing.Point(92, 210);
            this.tablaEventos.MultiSelect = false;
            this.tablaEventos.Name = "tablaEventos";
            this.tablaEventos.ReadOnly = true;
            this.tablaEventos.RowHeadersWidth = 82;
            this.tablaEventos.RowTemplate.Height = 33;
            this.tablaEventos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaEventos.Size = new System.Drawing.Size(880, 462);
            this.tablaEventos.TabIndex = 2;
            // 
            // botonInvestigar
            // 
            this.botonInvestigar.Location = new System.Drawing.Point(500, 748);
            this.botonInvestigar.Name = "botonInvestigar";
            this.botonInvestigar.Size = new System.Drawing.Size(132, 44);
            this.botonInvestigar.TabIndex = 3;
            this.botonInvestigar.Text = "Investigar";
            this.botonInvestigar.UseVisualStyleBackColor = true;
            this.botonInvestigar.Click += new System.EventHandler(this.botonInvestigar_Click);
            // 
            // botonNoInvestigar
            // 
            this.botonNoInvestigar.Location = new System.Drawing.Point(659, 748);
            this.botonNoInvestigar.Name = "botonNoInvestigar";
            this.botonNoInvestigar.Size = new System.Drawing.Size(172, 44);
            this.botonNoInvestigar.TabIndex = 4;
            this.botonNoInvestigar.Text = "No investigar";
            this.botonNoInvestigar.UseVisualStyleBackColor = true;
            this.botonNoInvestigar.Click += new System.EventHandler(this.botonNoInvestigar_Click);
            // 
            // botonCerrar
            // 
            this.botonCerrar.Location = new System.Drawing.Point(858, 748);
            this.botonCerrar.Name = "botonCerrar";
            this.botonCerrar.Size = new System.Drawing.Size(114, 43);
            this.botonCerrar.TabIndex = 5;
            this.botonCerrar.Text = "Cerrar";
            this.botonCerrar.UseVisualStyleBackColor = true;
            this.botonCerrar.Click += new System.EventHandler(this.botonCerrar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(87, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(319, 25);
            this.label2.TabIndex = 6;
            this.label2.Text = "Eventos pendientes de revisión:";
            // 
            // ReviewEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1068, 865);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.botonCerrar);
            this.Controls.Add(this.botonNoInvestigar);
            this.Controls.Add(this.botonInvestigar);
            this.Controls.Add(this.tablaEventos);
            this.Controls.Add(this.comboCarrera);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(12);
            this.Name = "ReviewEventForm";
            this.Text = "Revisar evento";
            this.Load += new System.EventHandler(this.ReviewEventForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tablaEventos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboCarrera;
        private System.Windows.Forms.DataGridView tablaEventos;
        private System.Windows.Forms.Button botonInvestigar;
        private System.Windows.Forms.Button botonNoInvestigar;
        private System.Windows.Forms.Button botonCerrar;
        private System.Windows.Forms.Label label2;
    }
}
