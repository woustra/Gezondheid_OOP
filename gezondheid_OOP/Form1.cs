namespace gezondheid_OOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Student student1 = new Student();
            student1.Naam = Naam.Text;
            student1.Fruit = Fruit.Text;
            student1.Sport = Sporten.Text;

            Uitslag_test.Text = student1.Uitslag_test();

        }
    }
}
