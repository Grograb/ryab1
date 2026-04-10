using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ryab1.Model;

namespace ryab1
{
    public partial class FormSeller : Parent
    {
        public FormSeller()
        {
            InitializeComponent();
        }



        private void FormSeller_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
