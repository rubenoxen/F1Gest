namespace F1GestGUI
{
    partial class F1GestApp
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.sistemaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inicializarBDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.administradorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nuevoPilotoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contratarPilotoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inscribirPilotoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.comisarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.anadirEventoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.revisarEventoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.investigarEventoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listadoSancionadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitButton = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sistemaToolStripMenuItem,
            this.administradorToolStripMenuItem,
            this.comisarioToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(600, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // sistemaToolStripMenuItem
            // 
            this.sistemaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.inicializarBDToolStripMenuItem,
            this.toolStripSeparator1,
            this.salirToolStripMenuItem});
            this.sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            this.sistemaToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.sistemaToolStripMenuItem.Text = "Sistema";
            // 
            // inicializarBDToolStripMenuItem
            // 
            this.inicializarBDToolStripMenuItem.Name = "inicializarBDToolStripMenuItem";
            this.inicializarBDToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.inicializarBDToolStripMenuItem.Text = "Inicializar BD";
            this.inicializarBDToolStripMenuItem.Click += new System.EventHandler(this.inicializarBDToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // administradorToolStripMenuItem
            // 
            this.administradorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nuevoPilotoToolStripMenuItem,
            this.contratarPilotoToolStripMenuItem,
            this.inscribirPilotoToolStripMenuItem,
            this.listadoSancionadosToolStripMenuItem});
            this.administradorToolStripMenuItem.Name = "administradorToolStripMenuItem";
            this.administradorToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
            this.administradorToolStripMenuItem.Text = "Administrador";
            // 
            // nuevoPilotoToolStripMenuItem
            // 
            this.nuevoPilotoToolStripMenuItem.Name = "nuevoPilotoToolStripMenuItem";
            this.nuevoPilotoToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
            this.nuevoPilotoToolStripMenuItem.Text = "Nuevo piloto";
            this.nuevoPilotoToolStripMenuItem.Click += new System.EventHandler(this.nuevoPilotoToolStripMenuItem_Click);
            // 
            // contratarPilotoToolStripMenuItem
            // 
            this.contratarPilotoToolStripMenuItem.Name = "contratarPilotoToolStripMenuItem";
            this.contratarPilotoToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
            this.contratarPilotoToolStripMenuItem.Text = "Contratar piloto";
            this.contratarPilotoToolStripMenuItem.Click += new System.EventHandler(this.contratarPilotoToolStripMenuItem_Click);
            // 
            // inscribirPilotoToolStripMenuItem
            // 
            this.inscribirPilotoToolStripMenuItem.Name = "inscribirPilotoToolStripMenuItem";
            this.inscribirPilotoToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
            this.inscribirPilotoToolStripMenuItem.Text = "Inscribir piloto en carrera";
            this.inscribirPilotoToolStripMenuItem.Click += new System.EventHandler(this.inscribirPilotoToolStripMenuItem_Click);
            // 
            // listadoSancionadosToolStripMenuItem
            // 
            this.listadoSancionadosToolStripMenuItem.Name = "listadoSancionadosToolStripMenuItem";
            this.listadoSancionadosToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
            this.listadoSancionadosToolStripMenuItem.Text = "Listado de sancionados";
            this.listadoSancionadosToolStripMenuItem.Click += new System.EventHandler(this.listadoSancionadosToolStripMenuItem_Click);
            // 
            // comisarioToolStripMenuItem
            // 
            this.comisarioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.anadirEventoToolStripMenuItem,
            this.revisarEventoToolStripMenuItem,
            this.investigarEventoToolStripMenuItem});
            this.comisarioToolStripMenuItem.Name = "comisarioToolStripMenuItem";
            this.comisarioToolStripMenuItem.Size = new System.Drawing.Size(73, 20);
            this.comisarioToolStripMenuItem.Text = "Comisario";
            // 
            // anadirEventoToolStripMenuItem
            // 
            this.anadirEventoToolStripMenuItem.Name = "anadirEventoToolStripMenuItem";
            this.anadirEventoToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.anadirEventoToolStripMenuItem.Text = "Añadir evento";
            this.anadirEventoToolStripMenuItem.Click += new System.EventHandler(this.anadirEventoToolStripMenuItem_Click);
            // 
            // revisarEventoToolStripMenuItem
            // 
            this.revisarEventoToolStripMenuItem.Name = "revisarEventoToolStripMenuItem";
            this.revisarEventoToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.revisarEventoToolStripMenuItem.Text = "Revisar evento";
            this.revisarEventoToolStripMenuItem.Click += new System.EventHandler(this.revisarEventoToolStripMenuItem_Click);
            // 
            // investigarEventoToolStripMenuItem
            // 
            this.investigarEventoToolStripMenuItem.Name = "investigarEventoToolStripMenuItem";
            this.investigarEventoToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.investigarEventoToolStripMenuItem.Text = "Investigar evento";
            this.investigarEventoToolStripMenuItem.Click += new System.EventHandler(this.investigarEventoToolStripMenuItem_Click);
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(490, 304);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(86, 26);
            this.exitButton.TabIndex = 1;
            this.exitButton.Text = "Salir";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // F1GestApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "F1GestApp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "F1Gest";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem sistemaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inicializarBDToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem administradorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nuevoPilotoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem contratarPilotoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inscribirPilotoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem comisarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem anadirEventoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem revisarEventoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem investigarEventoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listadoSancionadosToolStripMenuItem;
        private System.Windows.Forms.Button exitButton;
    }
}
