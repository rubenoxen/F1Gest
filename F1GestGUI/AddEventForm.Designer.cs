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
            this.label1 = new System.Windows.Forms.Label();
            this.comboCarrera = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.listaPilotos = new System.Windows.Forms.CheckedListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.fechaEvento = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.textoDescripcion = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numeroVuelta = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.comboTipo = new System.Windows.Forms.ComboBox();
            this.botonAñadir = new System.Windows.Forms.Button();
            this.botonCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numeroVuelta)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Carrera:";
            // 
            // comboCarrera
            // 
            this.comboCarrera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCarrera.FormattingEnabled = true;
            this.comboCarrera.Location = new System.Drawing.Point(155, 21);
            this.comboCarrera.Name = "comboCarrera";
            this.comboCarrera.Size = new System.Drawing.Size(335, 21);
            this.comboCarrera.TabIndex = 1;
            this.comboCarrera.SelectedIndexChanged += new System.EventHandler(this.comboCarrera_SelectedIndexChanged);
            this.comboCarrera.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.comboCarrera_Format);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Pilotos involucrados:";
            // 
            // listaPilotos
            // 
            this.listaPilotos.CheckOnClick = true;
            this.listaPilotos.FormattingEnabled = true;
            this.listaPilotos.Location = new System.Drawing.Point(155, 58);
            this.listaPilotos.Name = "listaPilotos";
            this.listaPilotos.Size = new System.Drawing.Size(335, 124);
            this.listaPilotos.TabIndex = 3;
            this.listaPilotos.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.listaPilotos_Format);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Instante:";
            // 
            // fechaEvento
            // 
            this.fechaEvento.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.fechaEvento.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fechaEvento.Location = new System.Drawing.Point(155, 196);
            this.fechaEvento.Name = "fechaEvento";
            this.fechaEvento.Size = new System.Drawing.Size(200, 20);
            this.fechaEvento.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 236);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Descripción:";
            // 
            // textoDescripcion
            // 
            this.textoDescripcion.Location = new System.Drawing.Point(155, 232);
            this.textoDescripcion.Multiline = true;
            this.textoDescripcion.Name = "textoDescripcion";
            this.textoDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textoDescripcion.Size = new System.Drawing.Size(335, 68);
            this.textoDescripcion.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(24, 318);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Vuelta:";
            // 
            // numeroVuelta
            // 
            this.numeroVuelta.Location = new System.Drawing.Point(155, 315);
            this.numeroVuelta.Name = "numeroVuelta";
            this.numeroVuelta.Size = new System.Drawing.Size(80, 20);
            this.numeroVuelta.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(24, 356);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Tipo de evento:";
            // 
            // comboTipo
            // 
            this.comboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTipo.FormattingEnabled = true;
            this.comboTipo.Location = new System.Drawing.Point(155, 353);
            this.comboTipo.Name = "comboTipo";
            this.comboTipo.Size = new System.Drawing.Size(200, 21);
            this.comboTipo.TabIndex = 11;
            // 
            // botonAñadir
            // 
            this.botonAñadir.Location = new System.Drawing.Point(290, 398);
            this.botonAñadir.Name = "botonAñadir";
            this.botonAñadir.Size = new System.Drawing.Size(105, 26);
            this.botonAñadir.TabIndex = 12;
            this.botonAñadir.Text = "Añadir evento";
            this.botonAñadir.UseVisualStyleBackColor = true;
            this.botonAñadir.Click += new System.EventHandler(this.botonAñadir_Click);
            // 
            // botonCerrar
            // 
            this.botonCerrar.Location = new System.Drawing.Point(404, 398);
            this.botonCerrar.Name = "botonCerrar";
            this.botonCerrar.Size = new System.Drawing.Size(86, 26);
            this.botonCerrar.TabIndex = 13;
            this.botonCerrar.Text = "Cerrar";
            this.botonCerrar.UseVisualStyleBackColor = true;
            this.botonCerrar.Click += new System.EventHandler(this.botonCerrar_Click);
            // 
            // AddEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.botonCerrar;
            this.ClientSize = new System.Drawing.Size(514, 446);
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
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEventForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Añadir evento";
            this.Load += new System.EventHandler(this.AddEventForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numeroVuelta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboCarrera;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckedListBox listaPilotos;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker fechaEvento;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textoDescripcion;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numeroVuelta;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboTipo;
        private System.Windows.Forms.Button botonAñadir;
        private System.Windows.Forms.Button botonCerrar;
    }
}
