using System.Diagnostics.Eventing.Reader;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(" do you want to continue ?", "conformation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("You clicked yes");
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("you clicked No");
            }
        }
    }
}
