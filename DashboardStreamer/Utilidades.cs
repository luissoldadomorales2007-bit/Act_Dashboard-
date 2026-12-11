using System;
using System.Diagnostics;
using System.Windows;

namespace DashboardStreamer
{
    public static class Utilidades
    {
        /// <summary>
        /// Abre una URL en el navegador predeterminado.
        /// UseShellExecute = true es obligatorio en .NET moderno.
        /// </summary>
        public static void AbrirUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo abrir {url}\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
