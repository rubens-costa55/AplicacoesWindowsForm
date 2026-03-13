namespace Q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num;
            num = Convert.ToInt32(txtnumero.Text);

            for (int i = 0; i <= 10; i++)
            {
                lsttabuada.Items.Add($" {num} X {i} = {num * i}");
            } 
        }
    }
}
