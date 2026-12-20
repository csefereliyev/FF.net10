
namespace FF
{
    public partial class Form3 : Form
    {
        public double goal;
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, out goal) || goal <= 0)
            {
                MessageBox.Show("Enter a valid goal!");
                return;
            }

            DialogResult d = MessageBox.Show("Do you want to change your goal?","Change",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (d == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
