using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;

        float fR = 0.0f;
        int iAcertouCount = 0;
        int iErrouCount = 0;

        int iPontos = 0;
        int iQuestaoAtual = 0;
        int iTempoRestante = 30;
        IDispatcherTimer timer;

        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private void btIniciar_Clicked(object sender, EventArgs e)
        {
            iAcertouCount = 0;
            iErrouCount = 0;
            iPontos = 0;
            iQuestaoAtual = 0;

            lbAcertou.Text = "Acertos: 0";
            lbErrou.Text = "Erros: 0";
            lbPontos.Text = "Pontos: 0";

            layoutConfig.IsVisible = false;
            layoutJogo.IsVisible = true;

            ProximaQuestao();
        }

        private void ProximaQuestao()
        {
            if (iQuestaoAtual >= 10)
            {
                EncerrarPartida();
                return;
            }

            iQuestaoAtual++;
            lbProgresso.Text = $"Questão {iQuestaoAtual} de 10";
            barProgresso.Progress = iQuestaoAtual / 10.0;

            GerarJogo();

            // Reabilita o botão para a nova questão
            btOK.IsEnabled = true;

            iTempoRestante = 30;
            AtualizarTimerDisplay();
            timer.Start();
        }

        private async void btOK_Clicked(object sender, EventArgs e)
        {
            // Bloqueia múltiplos cliques imediatamente
            btOK.IsEnabled = false;
            timer.Stop();

            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch (Exception)
            {
                await DisplayAlert("ERRO", "Digite um número válido!", "OK");
                btOK.IsEnabled = true; // Libera caso tenha sido apenas um erro de digitação
                timer.Start();
                return;
            }

            int pBase = 10;
            if (pickerDificuldade.SelectedIndex == 1) pBase = 20;
            if (pickerDificuldade.SelectedIndex == 2) pBase = 30;

            // Se o usuário acertou a resposta
            if (Math.Abs(fResult - fR) < 0.01f)
            {
                iAcertouCount++;
                lbAcertou.Text = $"Acertos: {iAcertouCount}";
                imR.Source = "win.png"; // Altera a imagem para vitória

                int pontosGanhos = pBase + iTempoRestante;
                iPontos += pontosGanhos;
                lbPontos.Text = $"Pontos: {iPontos}";
            }
            // Se o usuário errou a resposta
            else
            {
                iErrouCount++;
                lbErrou.Text = $"Erros: {iErrouCount}";
                imR.Source = "loose.png"; // Altera a imagem para derrota
            }

            // Aguarda os 2 segundos para visualização da imagem
            await Task.Delay(2000);
            imR.Source = "question.png";

            ProximaQuestao();
        }

        public void GerarJogo()
        {
            int maximo = 10;
            if (pickerDificuldade.SelectedIndex == 1) maximo = 50;
            if (pickerDificuldade.SelectedIndex == 2) maximo = 100;

            iLB1 = rand.Next(1, maximo + 1);
            iLB3 = rand.Next(1, maximo + 1);

            if (pickerOperacao.SelectedIndex == 0)
            {
                iLB2 = rand.Next(1, 5);
            }
            else
            {
                iLB2 = pickerOperacao.SelectedIndex;
            }

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            switch (iLB2)
            {
                case 1:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "+";
                    break;

                case 2:
                    fR = (iLB1 - iLB3);
                    lb2.Text = "-";
                    break;

                case 3:
                    fR = (iLB1 * iLB3);
                    lb2.Text = "*";
                    break;

                case 4:
                    fR = Convert.ToSingle(iLB1);
                    iLB1 = iLB1 * iLB3;
                    lb1.Text = Convert.ToString(iLB1);
                    lb2.Text = "÷";
                    break;
            }

            txR.Text = "";
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            iTempoRestante--;
            AtualizarTimerDisplay();

            if (iTempoRestante <= 0)
            {
                timer.Stop();
                btOK.IsEnabled = false;

                iErrouCount++;
                lbErrou.Text = $"Erros: {iErrouCount}";
                imR.Source = "loose.png";

                await Task.Delay(2000);
                imR.Source = "question.png";

                ProximaQuestao();
            }
        }

        private void AtualizarTimerDisplay()
        {
            lbTimer.Text = $"Tempo: {iTempoRestante}s";

            if (iTempoRestante <= 10)
                lbTimer.TextColor = Colors.Red;
            else
                lbTimer.TextColor = Colors.Green;
        }

        private async void EncerrarPartida()
        {
            timer.Stop();

            layoutJogo.IsVisible = false;
            layoutConfig.IsVisible = true;

            string classificacao = "Precisa Praticar";
            if (iAcertouCount >= 9) classificacao = "Excelente!";
            else if (iAcertouCount >= 7) classificacao = "Bom Desempenho!";
            else if (iAcertouCount >= 5) classificacao = "Regular";

            await DisplayAlert("Fim de Jogo!",
                $"Pontuação Final: {iPontos}\nAcertos: {iAcertouCount}/10\nClassificação: {classificacao}",
                "OK");
        }
    }
}