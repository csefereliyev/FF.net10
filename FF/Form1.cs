namespace FF
{
    public partial class Form1 : Form
    {
        public double weight;
        public double height;
        public double goal;
        public double calories;
        public double totalCalories = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (weight <= 0 || height <= 0)
            {
                MessageBox.Show("First enter your weight and height!");
                return;
            }

            if (goal <= 0)
            {
                MessageBox.Show("First set your goal!");
                return;
            }

            Form2 form2 = new Form2(weight, height, goal);

            if (form2.ShowDialog() == DialogResult.OK)
            {
                totalCalories += form2.calories;

                int progress = (int)(totalCalories / goal * 100);
                progress = Math.Min(progress, 100);
                progressBar1.Value = progress;
                label5.Text = progress + "%";

                label9.Text = totalCalories.ToString("F2") + " Kcal";
                dataGridView1.Rows.Add(DateTime.Now.ToString("dd.MM.yyyy"), totalCalories, progress + "%");
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("dd.MM.yyyy");
            progressBar1.Minimum = 0;
            progressBar1.Value = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();

            if (form3.ShowDialog() == DialogResult.OK)
            {
                goal = form3.goal;
            }
            label7.Text = goal.ToString("F2") + " Kcal";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();

            if (form4.ShowDialog() == DialogResult.OK)
            {
                weight = form4.weight;
                height = form4.height;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
