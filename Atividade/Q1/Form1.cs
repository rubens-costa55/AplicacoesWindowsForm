namespace Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnconverter_Click(object sender, EventArgs e)
        {
            double fah, celsius;

            celsius = Convert.ToDouble(txtCelsius.Text);

            fah = (celsius * 9 / 5) + 32;

            lblresultado.Text = fah.ToString();


        }
    }
}
