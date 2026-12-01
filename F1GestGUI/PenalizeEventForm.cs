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
    public partial class PenalizeEventForm : F1GestFormBase
    {
        protected Noted noted;

        public PenalizeEventForm()
        {
            InitializeComponent();
        }

        public PenalizeEventForm(IF1GestService s) : base(s)
        {
            InitializeComponent();
        }

        public PenalizeEventForm(IF1GestService s, Noted noted) : base(s)
        {
            this.noted = noted;
            InitializeComponent();
        }
    }
}
