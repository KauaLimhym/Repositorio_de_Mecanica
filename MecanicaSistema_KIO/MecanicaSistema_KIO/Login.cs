namespace MecanicaSistema_KIO
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btn_logar_Click(object sender, EventArgs e)
        {
            // Verificação se os campos combinam para autenticação
            if (txtLogin.Text == "jailson" && txtSenha.Text == "mendes")
            {
                //Instaciar outra tela a ser aberta
                telainicial menu = new telainicial();

                //Ocultar tela de login
                this.Hide();

                //Abrir a tela inical, o Menu
                menu.ShowDialog();
            }
        }
    }
}
