using System.Windows;

namespace DashboardStreamer
{
    public partial class PerfilWindow : Window
    {
        // Cambia estas URL por las tuyas
        private const string UrlGitHub = "https://github.com";
        private const string UrlLinkedIn = "https://www.linkedin.com";
        private const string UrlPortfolio = "https://example.com";

        public PerfilWindow()
        {
            InitializeComponent();
        }

        private void btnGitHub_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Abriendo GitHub...");
            Utilidades.AbrirUrl(UrlGitHub);
        }

        private void btnLinkedIn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Abriendo LinkedIn...");
            Utilidades.AbrirUrl(UrlLinkedIn);
        }

        private void btnPortfolio_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Abriendo Portfolio...");
            Utilidades.AbrirUrl(UrlPortfolio);
        }
    }
}
