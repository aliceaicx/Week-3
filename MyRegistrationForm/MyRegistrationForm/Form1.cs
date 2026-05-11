using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyRegistrationForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool isValid = true;

            if (txtName.Text == "")
            {
                errorProvider1.SetError(txtName, "Please type your name.");
                isValid = false;
            }

            if (txtEmail.Text == "")
            {
                errorProvider1.SetError(txtEmail, "Please type your email.");
                isValid = false;
            }

            if (txtPassword.Text == "")

            {
                errorProvider1.SetError(txtPassword, "Please type a password.");
                isValid = false;
            }
            if (cmbCountry.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbCountry, "Please select a country.");
                isValid = false;
            }

            if (rdoMale.Checked == false && rdoFemale.Checked == false && rdoOther.Checked == false)
            {
                errorProvider1.SetError(groupBox1, "Please select a gender.");
                isValid = false;
            }

            if (chkTerms.Checked == false)
            {
                errorProvider1.SetError(chkTerms, "You must agree to the terms.");
                isValid = false;
            }

            if (isValid == true)
            {
                MessageBox.Show("Registration Successful!", "Success!");
            }
        }
    }
}
