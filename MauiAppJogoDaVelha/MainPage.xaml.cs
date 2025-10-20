namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        Label vezdojogadorLabel;		
        bool jogoFinalizado = false; // Flag para controlar o estado do jogo

        public MainPage()
        {
            InitializeComponent();
            vezdojogadorLabel = this.FindByName<Label>("vezdojogador");			
		}

        private async void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // Se o jogo terminou, pergunta se quer iniciar nova partida
            if (jogoFinalizado)
            {
                bool novoJogo = await DisplayAlert("Nova Partida", "Quer iniciar nova partida?", "Sim", "Não");
                if (novoJogo)
                {
                    Zerar();
                    jogoFinalizado = false;
                }
                return;
            }

            btn.IsEnabled = false;

            if (vez == "X")
            {				
				btn.Text = "X";
                vez = "O";
            }
            else
            {
                btn.Text = "O";
                vez = "X";
            }

			vezdojogadorLabel.Text = $"Vez do Jogador {vez}";

			string vencedor = VerificarVencedor();
            if (!string.IsNullOrEmpty(vencedor))
            {
				vezdojogadorLabel.Text = "";
				await DisplayAlert("Resultado", $"O {vencedor} ganhou!", "OK");
				jogoFinalizado = true;
                return;
            }

            // Verifica empate (todos preenchidos e sem vencedor)
            if (TodosPreenchidos())
            {
				vezdojogadorLabel.Text = "";
				await DisplayAlert("Resultado", "Deu Velha!", "OK");				
				jogoFinalizado = true;
            }
        } // Fecha método

		private void Reiniciar_Clicked(object sender, EventArgs e)
		{
			Zerar();
			jogoFinalizado = false;
		}


		private string VerificarVencedor()
		{
			
			// Linhas
			if (btn10.Text == btn11.Text && btn11.Text == btn12.Text && !string.IsNullOrEmpty(btn10.Text))
			{
				DestacarVencedor(btn10, btn11, btn12);
				return btn10.Text;
			}
			if (btn20.Text == btn21.Text && btn21.Text == btn22.Text && !string.IsNullOrEmpty(btn20.Text))
			{
				DestacarVencedor(btn20, btn21, btn22);
				return btn20.Text;
			}
			if (btn30.Text == btn31.Text && btn31.Text == btn32.Text && !string.IsNullOrEmpty(btn30.Text))
			{
				DestacarVencedor(btn30, btn31, btn32);
				return btn30.Text;
			}

			// Colunas
			if (btn10.Text == btn20.Text && btn20.Text == btn30.Text && !string.IsNullOrEmpty(btn10.Text))
			{
				DestacarVencedor(btn10, btn20, btn30);
				return btn10.Text;
			}
			if (btn11.Text == btn21.Text && btn21.Text == btn31.Text && !string.IsNullOrEmpty(btn11.Text))
			{
				DestacarVencedor(btn11, btn21, btn31);
				return btn11.Text;
			}
			if (btn12.Text == btn22.Text && btn22.Text == btn32.Text && !string.IsNullOrEmpty(btn12.Text))
			{
				DestacarVencedor(btn12, btn22, btn32);
				return btn12.Text;
			}

			// Diagonais
			if (btn10.Text == btn21.Text && btn21.Text == btn32.Text && !string.IsNullOrEmpty(btn10.Text))
			{
				DestacarVencedor(btn10, btn21, btn32);
				return btn10.Text;
			}
			if (btn12.Text == btn21.Text && btn21.Text == btn30.Text && !string.IsNullOrEmpty(btn12.Text))
			{
				DestacarVencedor(btn12, btn21, btn30);
				return btn12.Text;
			}

			return null;
		}

		private bool TodosPreenchidos()
		{
			return !string.IsNullOrEmpty(btn10.Text) &&
				   !string.IsNullOrEmpty(btn11.Text) &&
				   !string.IsNullOrEmpty(btn12.Text) &&
				   !string.IsNullOrEmpty(btn20.Text) &&
				   !string.IsNullOrEmpty(btn21.Text) &&
				   !string.IsNullOrEmpty(btn22.Text) &&
				   !string.IsNullOrEmpty(btn30.Text) &&
				   !string.IsNullOrEmpty(btn31.Text) &&
				   !string.IsNullOrEmpty(btn32.Text);
		}

		void Zerar()
        {
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";
            btn20.Text = "";
            btn21.Text = "";
            btn22.Text = "";
            btn30.Text = "";
            btn31.Text = "";
            btn32.Text = "";

            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;
            btn20.IsEnabled = true;
            btn21.IsEnabled = true;
            btn22.IsEnabled = true;
            btn30.IsEnabled = true;
            btn31.IsEnabled = true;
            btn32.IsEnabled = true;

			btn10.TextColor = Colors.White;
			btn11.TextColor = Colors.White;
			btn12.TextColor = Colors.White;
			btn20.TextColor = Colors.White;
			btn21.TextColor = Colors.White;
			btn22.TextColor = Colors.White;
			btn30.TextColor = Colors.White;
			btn31.TextColor = Colors.White;
			btn32.TextColor = Colors.White;

			vez = "X"; // Opcional: reinicia sempre com X

			vezdojogadorLabel.Text = "Vez do Jogador X";
		}

		private void DestacarVencedor(Button b1, Button b2, Button b3)
		{
			b1.TextColor = Colors.Yellow;
			b2.TextColor = Colors.Yellow;
			b3.TextColor = Colors.Yellow;
		}

	} // Fecha classe

} // Fecha Namespace
