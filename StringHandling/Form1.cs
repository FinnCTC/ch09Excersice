using System.Text;

namespace StringHandling
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnParse_Click(object sender, EventArgs e)
        {
            try
            {
                string email = txtEmail.Text;
                email = email.Trim();
                string[] emailInfo = email.Split("@");
                string emailName = emailInfo[0];
                string emailWebsite = emailInfo[1];
                MessageBox.Show
                    (
                        "User Name: " + emailName + "\nDomain Name: " + emailWebsite
                    );
                }
            catch
            {
                MessageBox.Show
                    (
                        "Please enter a valid email.", "Error"
                    );
            }
        }

        private void btnFormat_Click(object sender, EventArgs e)
        {
            StringBuilder localInfo = new StringBuilder(txtCity.Text.Insert(txtCity.TextLength, ", ") + txtState.Text.Insert(txtState.TextLength, ", ").ToUpper() + txtZipCode.Text);
            localInfo.ToString();
            MessageBox.Show
                (
                    "City, State, Zip: " + localInfo
                );
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}