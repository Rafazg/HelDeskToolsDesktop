using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HelDeskTools
{
    public partial class ShellOutput : Form
    {
        public ShellOutput()
        {
            InitializeComponent();
        }

        public string OutputText
        {
            get { return richTextBox1.Text; }
            set { richTextBox1.Text = value; }
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
