namespace sueldotrabajador
{
    public partial class MainPage : ContentPage
    {
      

        public MainPage()
        {
            InitializeComponent();
        }

        private void Calcular_Clicked(object sender, EventArgs e)
        {
            try
            {
                // Convertir entradas
                double horas = Convert.ToDouble(txtHoras.Text);
                double pagoHora = Convert.ToDouble(txtPagoHora.Text);

                // Calcular sueldo
                double sueldo = horas * pagoHora;

                // Mostrar resultado
                lblResultado.Text = $"El sueldo semanal es: ${sueldo:F2}";
            }
            catch
            {
                lblResultado.Text = "Por favor ingrese valores válidos.";
                lblResultado.TextColor = Colors.Red;
            }
        }


    }

}
