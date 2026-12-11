using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace DashboardStreamer
{
    public partial class FestivalWindow : Window
    {
        // Unica fuente de informacion: la usan tanto los botones como las imagenes
        private static readonly Dictionary<string, (string Titulo, string Info)> Zonas = new()
        {
            ["escenario"] = ("Escenario principal", "Escenario principal: finales de los torneos y conciertos. Abierto de 10:00 a 22:00."),
            ["foodtruck"] = ("Food trucks", "Food trucks: comida y bebida de todo el mundo junto a la zona de descanso."),
            ["tienda"] = ("Tiendas", "Zona de tiendas: merchandising, perif\u00e9ricos y videojuegos con descuentos del festival."),
            ["vr"] = ("Realidad Virtual", "Zona VR: prueba los \u00faltimos dispositivos."),
            ["simuladores"] = ("Simuladores", "Zona Simuladores: cabinas de conducci\u00f3n y vuelo con asientos de movimiento."),
            ["indie"] = ("Zona Indie", "Zona Indie: juega a t\u00edtulos de estudios independientes y habla con sus creadores.")
        };

        public FestivalWindow()
        {
            InitializeComponent();
        }

        // Informacion general (enunciado original, ampliado con las nuevas zonas)
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Festival Gamer 2026\n" +
                "Escenario principal, zona de tiendas y food trucks\n" +
                "Realidad virtual, simuladores y zona indie");
        }

        // Nivel 2: un boton por zona
        private void btnZona_Click(object sender, RoutedEventArgs e)
        {
            MostrarZona((string)((FrameworkElement)sender).Tag);
        }

        // Nivel 3: pulsar sobre una imagen del plano
        private void Zona_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MostrarZona((string)((FrameworkElement)sender).Tag);
        }

        private void MostrarZona(string clave)
        {
            var zona = Zonas[clave];
            MessageBox.Show(zona.Info, zona.Titulo);
        }
    }
}
