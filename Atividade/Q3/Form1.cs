namespace Q3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnconverter_Click(object sender, EventArgs e)
        {
            double km, res;
            km = Convert.ToDouble(txtdistancia.Text);

            if (km <= 200)
            {
                res = km * 0.50;
            }
            else
            {
                res = km * 0.45;
            }

            lblresultado.Text = res.ToString();


        }
    }
}
