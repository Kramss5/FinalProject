using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class SignUp : Form
    {
                private string selectedRole = "";

        public SignUp()
        {
            InitializeComponent();
        }

        private void CreateAccButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedRole))
            {
                MessageBox.Show("Please select a role (Buyer/Renter or Agent/Owner) before creating an account.",
                                "Role Required",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Pass the selected role to the LoginPage
            LoginPage lpf = new LoginPage(selectedRole);
            lpf.Show();
            this.Hide();
        }

        private void radioButtonBR_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonBR.Checked)
            {
                selectedRole = "Buyer/Renter";
            }
        
        }

        private void radioButtonAO_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonAO.Checked)
            {
                selectedRole = "Agent/Owner";
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();

            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
