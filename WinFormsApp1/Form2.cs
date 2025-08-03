using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }

        private void lblRegister_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            MessageBox.Show($"Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();
            frmWelcome welcomeForm = new frmWelcome();
            welcomeForm.Show();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtFirstname.Clear();
            txtLastname.Clear();
        }
    }
}