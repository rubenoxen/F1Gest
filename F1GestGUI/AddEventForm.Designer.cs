namespace F1GestGUI
{
    partial class AddEventForm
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
            this.label2 = new System.Windows.Forms.Label();
            this.listaPilotos = new System.Windows.Forms.CheckedListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.fechaEvento = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.textoDescripcion = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numeroVuelta = new System.Windows.Forms.NumericUpDown();
            this.comboTipo = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.botonAñadir = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.comboCarrera = new System.Windows.Forms.ComboBox();
            this.botonCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numeroVuelta)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(38, 172);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(211, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Pilotos involucrados:";
            // 
            // listaPilotos
            // 
            this.listaPilotos.AccessibleName = "";
            this.listaPilotos.CheckOnClick = true;
            this.listaPilotos.FormattingEnabled = true;
            this.listaPilotos.Location = new System.Drawing.Point(291, 112);
            this.listaPilotos.Name = "listaPilotos";
            this.listaPilotos.Size = new System.Drawing.Size(319, 144);
            this.listaPilotos.TabIndex = 4;
            this.listaPilotos.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.listaPilotos_Format);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(41, 328);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "Instante:";
            // 
            // fechaEvento
            // 
            this.fechaEvento.AccessibleName = "";
            this.fechaEvento.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.fechaEvento.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fechaEvento.Location = new System.Drawing.Point(294, 325);
            this.fechaEvento.Name = "fechaEvento";
            this.fechaEvento.Size = new System.Drawing.Size(319, 31);
            this.fechaEvento.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(41, 448);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "Descripción:";
            // 
            // textoDescripcion
            // 
            this.textoDescripcion.AccessibleName = "";
            this.textoDescripcion.Location = new System.Drawing.Point(294, 417);
            this.textoDescripcion.Multiline = true;
            this.textoDescripcion.Name = "textoDescripcion";
            this.textoDescripcion.Size = new System.Drawing.Size(319, 87);
            this.textoDescripcion.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(41, 568);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 25);
            this.label5.TabIndex = 9;
            this.label5.Text = "Vuelta:";
            // 
            // numeroVuelta
            // 
            this.numeroVuelta.AccessibleName = "";
            this.numeroVuelta.Location = new System.Drawing.Point(294, 565);
            this.numeroVuelta.Name = "numeroVuelta";
            this.numeroVuelta.Size = new System.Drawing.Size(120, 31);
            this.numeroVuelta.TabIndex = 10;
            // 
            // comboTipo
            // 
            this.comboTipo.AccessibleName = "";
            this.comboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTipo.FormattingEnabled = true;
            this.comboTipo.Location = new System.Drawing.Point(294, 684);
            this.comboTipo.Name = "comboTipo";
            this.comboTipo.Size = new System.Drawing.Size(316, 33);
            this.comboTipo.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(41, 688);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(161, 25);
            this.label6.TabIndex = 11;
            this.label6.Text = "Tipo de evento:";
            // 
            // botonAñadir
            // 
            this.botonAñadir.AccessibleName = "";
            this.botonAñadir.Location = new System.Drawing.Point(638, 790);
            this.botonAñadir.Name = "botonAñadir";
            this.botonAñadir.Size = new System.Drawing.Size(169, 48);
            this.botonAñadir.TabIndex = 13;
            this.botonAñadir.Text = "Añadir evento";
            this.botonAñadir.UseVisualStyleBackColor = true;
            this.botonAñadir.Click += new System.EventHandler(this.botonAñadir_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(38, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Carrera:";
            // 
            // comboCarrera
            // 
            this.comboCarrera.AccessibleName = "";
            this.comboCarrera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCarrera.FormattingEnabled = true;
            this.comboCarrera.Location = new System.Drawing.Point(291, 32);
            this.comboCarrera.Name = "comboCarrera";
            this.comboCarrera.Size = new System.Drawing.Size(316, 33);
            this.comboCarrera.TabIndex = 1;
            this.comboCarrera.SelectedIndexChanged += new System.EventHandler(this.comboCarrera_SelectedIndexChanged);
            this.comboCarrera.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.comboCarrera_Format);
            // 
            // botonCerrar
            // 
            this.botonCerrar.Location = new System.Drawing.Point(830, 790);
            this.botonCerrar.Name = "botonCerrar";
            this.botonCerrar.Size = new System.Drawing.Size(99, 48);
            this.botonCerrar.TabIndex = 14;
            this.botonCerrar.Text = "Cerrar";
            this.botonCerrar.UseVisualStyleBackColor = true;
            this.botonCerrar.Click += new System.EventHandler(this.botonCerrar_Click);
            // 
            // AddEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(974, 899);
            this.Controls.Add(this.botonCerrar);
            this.Controls.Add(this.botonAñadir);
            this.Controls.Add(this.comboTipo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.numeroVuelta);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textoDescripcion);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.fechaEvento);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.listaPilotos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboCarrera);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(12);
            this.Name = "AddEventForm";
            this.Text = "Añadir evento";
            this.Load += new System.EventHandler(this.AddEventForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numeroVuelta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckedListBox listaPilotos;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker fechaEvento;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textoDescripcion;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numeroVuelta;
        private System.Windows.Forms.ComboBox comboTipo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button botonAñadir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboCarrera;
        private System.Windows.Forms.Button botonCerrar;
    }
}
