using System.Security.Cryptography.X509Certificates;

namespace Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            pessoa NovaPessoa = new pessoa();

            NovaPessoa.Nome = txtNome.Text;
            NovaPessoa.Idade = txtidade.Text;

            respositorio.adicionarpessoa.Add(NovaPessoa);
            lstpessoas.Items.Add($"{NovaPessoa.Nome} {NovaPessoa.Idade}"); 
        
        }
    }
}
