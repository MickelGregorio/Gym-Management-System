using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public partial class Login : Form
    {
        private int loginAttempts = 0;
        private const int maxAttempts = 3;
        public Login()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "admin" && txtPassword.Text == "password")
            {
                MessageBox.Show("Login Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form1 mainForm = new Form1();
                mainForm.Show();
                this.Hide();
                
            }
            else
            {
                loginAttempts++; // increment attempt counter
                if (loginAttempts >= maxAttempts)
                {
                    MessageBox.Show("Maximum login attempts reached. Application will close.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit(); // close the app
                }
                else
                {
                    MessageBox.Show($"Invalid Username or Password. Attempts remaining: {maxAttempts - loginAttempts}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}
