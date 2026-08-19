using System;

namespace BhaskaraApp1; // Substitua pelo namespace real do seu projeto

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        // 1. Tratamento de campos vazios e inválidos (Critério de Avaliação)
        if (!double.TryParse(EntryA.Text, out double a) ||
            !double.TryParse(EntryB.Text, out double b) ||
            !double.TryParse(EntryC.Text, out double c))
        {
            MostrarResultado("Por favor, preencha todos os campos com números válidos.", true);
            return;
        }

        // Validação extra matemática: A não pode ser zero.
        if (a == 0)
        {
            MostrarResultado("O coeficiente 'A' não pode ser zero em uma equação do 2º grau.", true);
            return;
        }

        // 2. Calcular o Delta: Δ = b² - 4ac
        double delta = Math.Pow(b, 2) - (4 * a * c);

        string textoResultado = $"Delta (Δ) = {delta:F2}\n\n";

        // 3. Regras de Negócio e Validações
        if (delta < 0)
        {
            // Delta negativo
            textoResultado += "A equação não possui raízes reais.";
        }
        else if (delta == 0)
        {
            // Delta zero
            double x = -b / (2 * a);
            textoResultado += $"Possui apenas uma raiz real:\nX = {x:F2}";
        }
        else
        {
            // Delta positivo (Equação: x = (-b ± √Δ) / 2a)
            double raizDelta = Math.Sqrt(delta);
            double x1 = (-b + raizDelta) / (2 * a);
            double x2 = (-b - raizDelta) / (2 * a);

            textoResultado += $"Possui duas raízes reais:\nX1 = {x1:F2}\nX2 = {x2:F2}";
        }

        MostrarResultado(textoResultado, false);
    }

    private void MostrarResultado(string mensagem, bool isErro)
    {
        LabelResultado.Text = mensagem;
        LabelResultado.TextColor = isErro ? Colors.Red : Colors.DarkGreen;
        LabelResultado.IsVisible = true;
    }
}