namespace Rolar_dados
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void RolarDadoBtn_Clicked(object sender, EventArgs e)
        {
            int lados = Convert.ToInt32(QtdLadosPck.SelectedItem);
            int valor;
            
            Random random = new();
            valor = random.Next(1, lados + 1);
            ExibirNumeroLabel.Text = Convert.ToString(valor);



        }
    }
}