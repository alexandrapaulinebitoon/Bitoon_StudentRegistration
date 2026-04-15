using System;
using System.Windows.Forms;

namespace StudentRegistration
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            new StudentRegistration().ShowDialog();
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            new StudentList().ShowDialog();
        }
    }
}