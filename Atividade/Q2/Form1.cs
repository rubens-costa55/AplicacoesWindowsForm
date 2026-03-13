namespace Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnconverter_Click(object sender, EventArgs e)
        {
            double dolar, quantidade, res;

            dolar = Convert.ToDouble(txtcotacao.Text);

            quantidade = Convert.ToDouble(txtquantidade.Text);
                        
            res = quantidade * dolar;

            lblresultado.Text = res.ToString("F2");


        }
    }
}
