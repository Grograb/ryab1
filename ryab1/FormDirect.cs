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
    public partial class FormDirect : Parent
    {
        public FormDirect()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormDirect_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
