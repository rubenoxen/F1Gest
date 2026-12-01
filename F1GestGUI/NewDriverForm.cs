using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class NewDriverForm : F1GestFormBase
    {
        public NewDriverForm()
        {
            InitializeComponent();
        }

        public NewDriverForm(IF1GestService s) : base(s)
        {
            InitializeComponent();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            string code = codeTextBox.Text.Trim();
            string name = nameTextBox.Text.Trim();
            string nationality = nationalityTextBox.Text.Trim();
            int number = (int)numberNumericUpDown.Value;

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(nationality))
            {
                MessageBox.Show(this, "Debes rellenar todos los campos.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Driver driver = new Driver(code, name, nationality, number);
                service.AddDriver(driver);

                MessageBox.Show(this, "Piloto añadido correctamente.", "Nuevo piloto",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(this, ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
