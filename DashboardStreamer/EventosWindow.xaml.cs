using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace DashboardStreamer
{
    public partial class EventosWindow : Window
    {
        private record Zona(string Nombre, string Descripcion, string Imagen, int Asistentes);

        private readonly Dictionary<string, Zona> zonas = new()
        {
            ["auditorio"] = new Zona("Auditorio",
                "Charlas principales y keynotes. Aforo: 500 personas.", "auditorio.png", 450),
            ["taller"] = new Zona("Taller",
                "Talleres pr\u00e1cticos de programaci\u00f3n, IA y ciberseguridad. Aforo: 120 personas.", "taller.png", 95),
            ["networking"] = new Zona("Networking",
                "Espacio para conocer a otros profesionales, reclutadores y startups.", "networking.png", 180),
            ["expositores"] = new Zona("Expositores",
                "Stands de empresas y patrocinadores con demostraciones de producto.", "expositores.png", 320)
        };

        private Zona? zonaActual;

        public EventosWindow()
        {
            InitializeComponent();
        }

        // Cambiar textos dinamicamente (formulario)
        private void btnActualizarNombre_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombreEvento.Text.Trim();
            if (nombre.Length == 0)
            {
                MessageBox.Show("Escribe un nombre para el evento.", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            txtTituloEvento.Text = nombre;
            Title = $"{nombre} - Organizador de Eventos Tech";
            MessageBox.Show($"Nombre del evento actualizado a: {nombre}");
        }

        // Botones de zona: cambian texto e imagen
        private void btnZona_Click(object sender, RoutedEventArgs e)
        {
            SeleccionarZona((string)((FrameworkElement)sender).Tag);
        }

        // Pulsar sobre una zona del plano: selecciona y muestra MessageBox
        private void Zona_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SeleccionarZona((string)((FrameworkElement)sender).Tag);
            MessageBox.Show(zonaActual!.Descripcion, zonaActual.Nombre);
        }

        private void SeleccionarZona(string clave)
        {
            zonaActual = zonas[clave];

            txtZonaNombre.Text = zonaActual.Nombre;
            txtZonaDescripcion.Text = zonaActual.Descripcion;
            txtSubtitulo.Text = $"Zona seleccionada: {zonaActual.Nombre}";
            imgZona.Source = new BitmapImage(
                new Uri($"pack://application:,,,/Images/{zonaActual.Imagen}"));
        }

        // Informacion personalizada de la zona seleccionada
        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            if (zonaActual == null)
            {
                MessageBox.Show("Selecciona primero una zona.", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBox.Show(
                $"{zonaActual.Descripcion}\n\nAsistentes ahora mismo: {zonaActual.Asistentes}",
                zonaActual.Nombre);
        }

        // Estadisticas del evento
        private void btnEstadisticas_Click(object sender, RoutedEventArgs e)
        {
            int total = zonas.Values.Sum(z => z.Asistentes);
            Zona masConcurrida = zonas.Values.OrderByDescending(z => z.Asistentes).First();

            string detalle = string.Join("\n", zonas.Values.Select(z => $"  \u2022 {z.Nombre}: {z.Asistentes}"));

            txtEstadisticas.Text = $"Asistentes totales: {total}";
            MessageBox.Show(
                $"Estad\u00edsticas del evento\n\n{detalle}\n\nTotal: {total}\nZona m\u00e1s concurrida: {masConcurrida.Nombre}",
                "Estad\u00edsticas");
        }

        // Abrir sitios web de patrocinadores
        private void btnPatrocinador_Click(object sender, RoutedEventArgs e)
        {
            Utilidades.AbrirUrl((string)((Button)sender).Tag);
        }
    }
}
