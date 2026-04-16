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
    public partial class LoginPage : Form
    {
        private string userRole = "";
        public LoginPage(string role)
        {
            InitializeComponent();
            userRole = role;
        }

        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginPage_Load(object sender, EventArgs e)
        {

        }

        private void SigninButton_Click(object sender, EventArgs e)
        {
            string email = textBoxEmail.Text;     // Replace with your actual textbox name
            string password = textBoxPass.Text;  // Replace with your actual textbox name

            // Basic validation
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Navigate based on the role from SignUp
            if (userRole == "Buyer/Renter")
            {
                CustomerDashboardForm customerDash = new CustomerDashboardForm();
                customerDash.Show();
                this.Hide();
            }
            else if (userRole == "Agent/Owner")
            {
                OwnerDashBoard ownerDash = new OwnerDashBoard();
                ownerDash.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Role not specified. Please sign up again.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                // Go back to SignUp
                SignUp signUp = new SignUp();
                signUp.Show();
                this.Hide();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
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
