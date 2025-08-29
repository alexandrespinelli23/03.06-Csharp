namespace _03._06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double minimo, maximo, media;
            minimo = double.Parse(textBox1.Text);
            maximo = double.Parse(textBox2.Text);
            media = (minimo + maximo) / 2;
            textBox3.Text = media.ToString();
            if (media <= 5)
            {
                MessageBox.Show("Quantidade baixa, renovar estoque");

            }
            else
            {
                MessageBox.Show("Quantidade normal");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
        }
    }
}
