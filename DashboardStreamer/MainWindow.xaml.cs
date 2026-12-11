using System;
using System.Windows;
using System.Windows.Media.Imaging;

namespace DashboardStreamer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // ---------- Actividad 2: Dashboard ----------

        private void btnSeguidores_Click(object sender, RoutedEventArgs e)
        {
            MostrarResultado("Tienes 12.458 seguidores", "seguidores.png");
        }

        private void btnSubs_Click(object sender, RoutedEventArgs e)
        {
            MostrarResultado("Tienes 823 suscriptores", "suscriptores.png");
        }

        // RETO 1: tercer boton
        private void btnIngresos_Click(object sender, RoutedEventArgs e)
        {
            MostrarResultado("Tus ingresos de este mes: 1.340 \u20ac", "ingresos.png");
        }

        // RETO 2: cambia el texto y la imagen segun el boton pulsado
        private void MostrarResultado(string texto, string imagen)
        {
            txtResultado.Text = texto;
            imgResultado.Source = new BitmapImage(
                new Uri($"pack://application:,,,/Images/{imagen}"));
        }

        // ---------- Acceso al resto de actividades ----------

        private void btnPerfil_Click(object sender, RoutedEventArgs e)
        {
            new PerfilWindow().Show();
        }

        private void btnFestival_Click(object sender, RoutedEventArgs e)
        {
            new FestivalWindow().Show();
        }

        private void btnEventos_Click(object sender, RoutedEventArgs e)
        {
            new EventosWindow().Show();
        }
    }
}
