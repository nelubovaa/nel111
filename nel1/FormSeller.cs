using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using nel1.Model;


namespace nel1
{
    public partial class FormSeller : ParentForm
    {
        public FormSeller()
        {
            InitializeComponent();
        }

        private void FormSeller_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
