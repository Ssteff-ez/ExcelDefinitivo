using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace GUI.View
{
    public partial class PantallaTurnosView : Window
    {
        private DispatcherTimer timer; //temporizador que ejcutara segun se precise
        private int turnoActual = 0;
        private int totalTurnos = 0;
        private bool sistemaIniciado = false; // Indica si el sistema ha sido iniciado o no
        public PantallaTurnosView()
        {
            InitializeComponent();
            // Configurar el timer
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3); // minutos entre turnos
            timer.Tick += Timer_Tick; //se llama al tick del timer cada que pase tiempo
        }

        private void Timer_Tick(object sender, EventArgs e) //pase automaticamente el turno
        {
            AvanzarTurno();
        }

        private void AceptarTurnos_Click(object sender, RoutedEventArgs e) //lee el numero ingresado en el txtbox
        {
            if (int.TryParse(NumeroTurnosInput.Text, out int numero) && numero > 0)
            {
                totalTurnos = numero; //guarda el numero de turnos
                turnoActual = 0;
                sistemaIniciado = false;

                ActualizarVisualizacion();
                ActualizarEstado("Sistema Configurado - Listo para Iniciar", "#4CAF50");

                MessageBox.Show($"Sistema configurado con {totalTurnos} turnos",
                               "✓ Configuración Exitosa",
                               MessageBoxButton.OK,
                               MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Por favor ingrese un número válido mayor a 0",
                               "Error de Configuración",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
            }
        }

        private void Iniciar_Click(object sender, RoutedEventArgs e)
        {
            if (totalTurnos == 0)
            {
                MessageBox.Show("Por favor configure el número de turnos primero",
                               "Configuración Requerida",
                               MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            if (!sistemaIniciado)
            {
                turnoActual = 1;
                sistemaIniciado = true;
            }

            timer.Start();
            IniciarBtn.IsEnabled = false; //Desactiva el boton iniciar
            DetenerBtn.IsEnabled = true; //Activa el boton detener
            ActualizarEstado("Sistema en Marcha - Avance Automático", "#4CAF50");
            ActualizarVisualizacion();
        }

        private void Detener_Click(object sender, RoutedEventArgs e) //Detiene el avance automatico
        {
            timer.Stop();
            IniciarBtn.IsEnabled = true; //Activa el boton iniciar
            DetenerBtn.IsEnabled = false; //Desactiva el boton detener
            ActualizarEstado("Sistema Pausado", "#FF9800");
        }

        private void Siguiente_Click(object sender, RoutedEventArgs e)
        {
            if (totalTurnos == 0)
            {
                MessageBox.Show("Por favor configure el número de turnos primero",
                               "Configuración Requerida",
                               MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            if (!sistemaIniciado) //si no se ha iniciado el sistema, inicia en el primer turno
            {
                turnoActual = 1;
                sistemaIniciado = true;
            }
            else
            {
                AvanzarTurno();
            }

            ActualizarVisualizacion();
        }

        private void Reiniciar_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop(); //Detiene el timer
            turnoActual = 0; //Reinicia el turno actual
            sistemaIniciado = false;

            IniciarBtn.IsEnabled = true;
            DetenerBtn.IsEnabled = false;

            ActualizarVisualizacion();
            ActualizarEstado("Sistema Reiniciado - Listo para Iniciar", "#2196F3");
        }

        private void AvanzarTurno() //avanza al siguiente turno
        {
            if (turnoActual < totalTurnos)
            {
                turnoActual++;
                ActualizarVisualizacion();
            }
            else
            {
                timer.Stop();
                IniciarBtn.IsEnabled = true;
                DetenerBtn.IsEnabled = false;
                ActualizarEstado("Todos los Turnos Completados", "#4CAF50");

                MessageBox.Show("Se han atendido todos los turnos del día",
                               "✓ Turnos Completados",
                               MessageBoxButton.OK,
                               MessageBoxImage.Information);
            }
        }

        private void ActualizarVisualizacion()
        {
            TurnoActualText.Text = turnoActual.ToString("D3"); //Muestra el turno actual con 3 digitos
            int restantes = totalTurnos - turnoActual;//Calcula los turnos restantes
            TurnosRestantesText.Text = $"Turnos Restantes: {restantes} de {totalTurnos}"; //Muestra los turnos restantes
        }

        private void ActualizarEstado(string texto, string colorHex) //Actualiza el estado del sistema
        {
            EstadoText.Text = texto; //Actualiza el texto del estado
            EstadoIcon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorHex));
        }

        private void NumeroTurnosInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Solo permitir números
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$"); //verifica que se escribio solo un numero
            //si e.Handlesd es true, significa que el evento fue manejado y el texto no se agregara al textbox
        }
    }
}
