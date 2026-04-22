using System;
using System.Globalization;

namespace proyecto12
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btnCalcular_Clicked(object sender, EventArgs e)
        {
            // Cambia coma por punto automáticamente (muy importante)
            string alturaTexto = Altura.Text?.Replace(",", ".");
            string pesoTexto = Peso.Text?.Replace(",", ".");

            if (string.IsNullOrWhiteSpace(alturaTexto) || string.IsNullOrWhiteSpace(pesoTexto))
            {
                lblEstado.Text = "⚠️ Completa todos los campos";
                lblEstado.TextColor = Colors.Red;
                return;
            }

            if (!double.TryParse(alturaTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out double altura) ||
                !double.TryParse(pesoTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out double peso))
            {
                lblEstado.Text = "⚠️ Datos inválidos";
                lblEstado.TextColor = Colors.Red;
                return;
            }

            if (altura <= 0 || peso <= 0)
            {
                lblEstado.Text = "⚠️ Valores deben ser mayores a 0";
                lblEstado.TextColor = Colors.Red;
                return;
            }

            double imc = peso / (altura * altura);
            lblResultadoIMC.Text = imc.ToString("F2");

            string mensaje;
            Color color;

            if (imc < 18.5)
            {
                mensaje = "Bajo peso";
                color = Colors.Orange;
            }
            else if (imc < 25)
            {
                mensaje = "Peso normal";
                color = Colors.Green;
            }
            else if (imc < 30)
            {
                mensaje = "Sobrepeso";
                color = Colors.OrangeRed;
            }
            else
            {
                mensaje = "Obesidad";
                color = Colors.Red;
            }

            lblEstado.Text = $"📊 {mensaje}";
            lblEstado.TextColor = color;
        }
    }
}