namespace FF
{
    public partial class Form2 : Form
    {
        public double weight;
        public double height;
        public double goal;
        public double calories;
        public Form2(double userWeight, double userHeight, double userGoal)
        {
            InitializeComponent();
            weight = userWeight;
            height = userHeight;
            goal = userGoal;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(comboBox2.Text))
            {
                MessageBox.Show("Fill all gaps", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string exercise = comboBox1.Text;
                double duration = double.Parse(comboBox2.Text);
                double distance = double.Parse(textBox2.Text);

                double met; //Metabolic Equivalent of Task (метаболический эквивалент физической активности).
                switch (exercise)
                {
                    case "Walking":
                        met = 3.5;
                        break;
                    case "Running":
                        met = 8.0;
                        break;
                    case "Cycling":
                        met = 6.0;
                        break;
                    case "Swimming":
                        met = 6.0;
                        break;
                    default:
                        MessageBox.Show("Choose valid exercise");
                        return;
                }
                calories = (met * 3.5 * duration * weight) / 200;
                textBox1.Text = calories.ToString("F2");
                if (calories >= goal)
                {
                    MessageBox.Show("Congratulations! You reached your goal!");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.Text = "";
            comboBox2.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (calories <= 0)
            {
                MessageBox.Show("First calculate your calories!");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
