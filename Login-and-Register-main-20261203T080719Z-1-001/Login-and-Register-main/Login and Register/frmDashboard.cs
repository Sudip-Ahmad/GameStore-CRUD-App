using System;
using System.Windows.Forms;

namespace Login_and_Register
{
    public partial class frmDashboard : Form
    {
        private readonly User currentUser;

        public frmDashboard(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Hello, welcome to the dashboard, " + currentUser.Username + "!";
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            var employeeForm = new Form1();
            employeeForm.FormClosed += (s, args) => this.Show();
            employeeForm.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new frmLogin().Show();
            this.Close();
        }
    }
}
