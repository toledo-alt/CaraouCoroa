namespace CaraouCoroa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int count;
        Random random = new Random();
        bool choice;
        bool face;

        private void button1_Click(object sender, EventArgs e)
        {
            count = 0;
            timer1.Start();
            timer1.Interval = 10;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\Gustavo\\Downloads\\cara.jpg");
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\Gustavo\\Downloads\\coroa.jpg");
        }



        private void timer1_Tick(object sender, EventArgs e)
        {
            count = count + 1;
            timer1.Interval = timer1.Interval + 1;

            int n = random.Next(0, 100);
            if (n % 2 == 0)
            {
                pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\Gustavo\\Downloads\\cara.jpg");
            }
            else
            {
                pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\Gustavo\\Downloads\\coroa.jpg");
            }

            if (count > 40)
            {
                timer1.Stop();

                choice = radioButton1.Checked;
                int nF = random.Next(0, 100);
                if (nF % 2 == 0)
                {
                    face = true;
                    pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\Gustavo\\Downloads\\cara.jpg");
                }
                else
                {
                    face = false;
                    pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\Gustavo\\Downloads\\coroa.jpg");
                }

                if ((face && choice) || (!face && !choice))
                {
                    MessageBox.Show("Você ganhou!");

                }
                else
                {
                    MessageBox.Show("Você perdeu!");




                }

            }
        }
    }
}
