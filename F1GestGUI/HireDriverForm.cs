using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class HireDriverForm : F1GestFormBase
    {
        public HireDriverForm()
        {
            InitializeComponent();
        }

        public HireDriverForm(IF1GestService s) : base(s)
        {
            InitializeComponent();
        }
    }
}
