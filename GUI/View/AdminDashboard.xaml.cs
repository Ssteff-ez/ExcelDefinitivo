using BLL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace GUI.View
{
    public partial class AdminView : Window
    {

        private EstudianteService estudianteService;
        private ReservaService reservaService;
        private ObservableCollection<Estudiante> estudiantes;
        private ObservableCollection<Reserva> reservas;
        private DetalleCompraService detalleCompraService;
        private ObservableCollection<DetalleCompra> compras;
        private TelegramBotService telegramBot;

        // Timer para actualizar fecha/hora
        private DispatcherTimer timer;

        public AdminView()
        {
            InitializeComponent();
            InicializarCapas();
            InicializarTimer();
            CargarDatos();
            ActualizarFechaHora();

            IniciarBotTelegram();
        }
        private void InicializarCapas()
        {
            estudianteService = new EstudianteService();
            reservaService = new ReservaService();
            detalleCompraService = new DetalleCompraService();

            estudiantes = new ObservableCollection<Estudiante>();
            reservas = new ObservableCollection<Reserva>();
            compras = new ObservableCollection<DetalleCompra>();

            telegramBot = new TelegramBotService();
            telegramBot.OnLog += mensaje =>
            {
                // Opcional: mostrar logs en la interfaz
                Console.WriteLine(mensaje);
            };
        }

        private async void IniciarBotTelegram()
        {
            try
            {
                string token = "8108922624:AAFCaiTg-e_4sCQ_wHb_NIyLniJ3Aw9TZnw";

                Console.WriteLine("🔄 Iniciando bot de Telegram...");

                bool iniciado = await telegramBot.IniciarBot(token);

                if (iniciado)
                {
                    Console.WriteLine("✅ Bot de Telegram iniciado correctamente");

                    MessageBox.Show(
                        "✅ Bot de Telegram activo\n\n" +
                        "Los estudiantes ya pueden interactuar con el bot.",
                        "Bot de Telegram",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    Console.WriteLine("❌ Error al iniciar bot de Telegram");

                    var result = MessageBox.Show(
                        "❌ No se pudo iniciar el bot de Telegram\n\n" +
                        "Posibles causas:\n" +
                        "• Sin conexión a internet\n" +
                        "• Token inválido o expirado\n" +
                        "• Firewall bloqueando la conexión\n\n" +
                        "¿Deseas continuar sin el bot?\n" +
                        "(Puedes intentar reiniciarlo más tarde)",
                        "Error - Bot de Telegram",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.No)
                    {
                        // Volver al login
                        LoginView loginView = new LoginView();
                        loginView.Show();
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Excepción al iniciar bot: {ex.Message}");

                var result = MessageBox.Show(
                    $"❌ Error crítico al iniciar el bot:\n\n" +
                    $"{ex.Message}\n\n" +
                    "¿Deseas continuar sin el bot?",
                    "Error Crítico",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Error);

                if (result == MessageBoxResult.No)
                {
                    LoginView loginView = new LoginView();
                    loginView.Show();
                    this.Close();
                }
            }
        }

        private void InicializarTimer()
        {
            // Timer para actualizar la fecha y hora cada segundo
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ActualizarFechaHora();
        }

        private void ActualizarFechaHora()
        {
            txtFechaHora.Text = DateTime.Now.ToString("dd '/' MMMM '/' yyyy / HH:mm:ss");
        }

        private void CargarDatos()
        {
            CargarUltimasReservas();
            CargarMetricasDashboard();
        }

        // DASHBOARD - MÉTRICAS
        private void CargarMetricasDashboard()
        {
            try
            {
                // Cargar total de estudiantes activos
                var resultadoActivos = estudianteService.ObtenerEstudiantesActivos();
                if (resultadoActivos.Exito && resultadoActivos.DataList != null)
                {
                    txtEstudiantesActivos.Text = resultadoActivos.DataList.Count.ToString();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar métricas: {ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void CargarUltimasReservas()
        {
            try
            {
                var resultado = reservaService.ObtenerTodos();

                if (resultado.Exito && resultado.DataList != null && resultado.DataList.Count > 0)
                {
                    // Tomar solo las últimas 10 reservas
                    var ultimasReservas = resultado.DataList
                        .OrderByDescending(r => r.FechaReserva)
                        .Take(20)
                        .ToList();

                    dgUltimasReservas.ItemsSource = ultimasReservas;

                    // Actualizar métrica de reservas en el dashboard
                    txtReservas.Text = resultado.DataList.Count.ToString();
                }
                else
                {
                    dgUltimasReservas.ItemsSource = null;
                    txtReservas.Text = "0";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar últimas reservas: {ex.Message}");
                dgUltimasReservas.ItemsSource = null;
                txtReservas.Text = "0";
            }
        }

        // EVENTOS DE NAVEGACIÓN DEL MENÚ
        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            // Mostrar panel Dashboard, ocultar los demás
            panelDashboard.Visibility = Visibility.Visible;
            panelEstudiantes.Visibility = Visibility.Collapsed;
            PanelReservas.Visibility = Visibility.Collapsed;
            PanelCompras.Visibility = Visibility.Collapsed;

            // Recargar métricas
            CargarMetricasDashboard();
        }

        private void BtnEstudiantes_Click(object sender, RoutedEventArgs e)
        {
            // Mostrar panel Estudiantes, ocultar los demás
            panelDashboard.Visibility = Visibility.Collapsed;
            panelEstudiantes.Visibility = Visibility.Visible;
            PanelReservas.Visibility = Visibility.Collapsed;
            PanelCompras.Visibility = Visibility.Collapsed;

            CargarEstudiantes();
        }

        private void BtnReservas_Click(object sender, RoutedEventArgs e)
        {
            // Mostrar panel Reservas, ocultar los demás
            panelDashboard.Visibility = Visibility.Collapsed;
            panelEstudiantes.Visibility = Visibility.Collapsed;
            PanelReservas.Visibility = Visibility.Visible;
            PanelCompras.Visibility = Visibility.Collapsed;

            // Cargar reservas
            CargarReservas();
        }

        private void BtnCompras_Click(object sender, RoutedEventArgs e)
        {
            // Mostrar panel Compras, ocultar los demás
            panelDashboard.Visibility = Visibility.Collapsed;
            panelEstudiantes.Visibility = Visibility.Collapsed;
            PanelReservas.Visibility = Visibility.Collapsed;
            PanelCompras.Visibility = Visibility.Visible;

            // Cargar compras
            CargarCompras();
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("¿Estás seguro que deseas cerrar sesión?\n\n" +
                "NOTA: El bot de Telegram se detendrá.",
                "Confirmar",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // ⬇️ NUEVO: Detener el bot
                telegramBot?.DetenerBot();

                timer?.Stop();

                LoginView loginView = new LoginView();
                loginView.Show();
                this.Close();
            }
        }

        // MÓDULO: ESTUDIANTES
        private void CargarEstudiantes()
        {
            try
            {
                // Mostrar cursor de espera
                this.Cursor = Cursors.Wait;

                // Obtener estudiantes desde el servicio
                var resultado = estudianteService.ObtenerTodos();

                if (resultado.Exito)
                {
                    if (resultado.DataList != null && resultado.DataList.Count > 0)
                    {
                        // Cargar datos en la colección
                        estudiantes = new ObservableCollection<Estudiante>(resultado.DataList);

                        // Asignar al DataGrid
                        dgEstudiantes.ItemsSource = estudiantes;

                        // Opcional: Mostrar mensaje de éxito en consola o log
                        Console.WriteLine($"Se cargaron {estudiantes.Count} estudiantes");
                    }
                    else
                    {
                        // No hay estudiantes
                        estudiantes = new ObservableCollection<Estudiante>();
                        dgEstudiantes.ItemsSource = estudiantes;

                        MessageBox.Show("No hay estudiantes registrados en el sistema.",
                                      "Información",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
                else
                {
                    // Error al cargar
                    MessageBox.Show($"Error al cargar estudiantes:\n\n{resultado.Mensaje}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);

                    // Limpiar DataGrid
                    estudiantes = new ObservableCollection<Estudiante>();
                    dgEstudiantes.ItemsSource = estudiantes;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al cargar estudiantes:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);

                // Limpiar DataGrid en caso de error
                estudiantes = new ObservableCollection<Estudiante>();
                dgEstudiantes.ItemsSource = estudiantes;
            }
            finally
            {
                // Restaurar cursor normal
                this.Cursor = Cursors.Arrow;
            }
        }

        private void BtnNuevoEstudiante_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Abrir ventana de registro existente
                SignUpView signUpView = new SignUpView();

                // Mostrar como diálogo modal
                signUpView.ShowDialog();

                // Después de cerrar el formulario, recargar la lista
                CargarEstudiantes();
                CargarMetricasDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir formulario de registro:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void BtnEditarEstudiante_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Obtener el estudiante seleccionado
                Button btn = sender as Button;
                if (btn == null) return;

                // Obtener el estudiante directamente del DataContext
                var estudiante = btn.DataContext as Estudiante;

                if (estudiante != null)
                {
                    // Abrir ventana de edición
                    EditarEstudianteView editarView = new EditarEstudianteView(estudiante);

                    // Mostrar como diálogo modal
                    bool? resultado = editarView.ShowDialog();

                    // Si se guardaron los cambios, recargar la lista
                    if (resultado == true)
                    {
                        CargarEstudiantes();
                        CargarMetricasDashboard();

                        MessageBox.Show("Los cambios se han guardado correctamente.",
                                      "Información",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show("No se pudo obtener el estudiante seleccionado.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar estudiante:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void BtnEliminarEstudiante_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Forma alternativa más sencilla
                Button btn = sender as Button;
                if (btn == null) return;

                // Obtener el estudiante directamente del DataContext del botón
                var estudiante = btn.DataContext as Estudiante;

                if (estudiante == null)
                {
                    MessageBox.Show("No se pudo obtener el estudiante seleccionado.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // Confirmar eliminación
                var result = MessageBox.Show(
                    $"¿Estás seguro que deseas eliminar a:\n\n" +
                    $"{estudiante.NombreCompleto}?\n" +
                    $"Documento: {estudiante.Documento}\n\n" +
                    "Esta acción no se puede deshacer.",
                    "Confirmar Eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    this.Cursor = Cursors.Wait;

                    var resultadoEliminar = estudianteService.Eliminar(estudiante.IdEstudiante);

                    this.Cursor = Cursors.Arrow;

                    if (resultadoEliminar.Exito)
                    {
                        MessageBox.Show("Estudiante eliminado exitosamente.",
                                      "Éxito",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);

                        CargarEstudiantes();
                        CargarMetricasDashboard();
                    }
                    else
                    {
                        MessageBox.Show($"Error al eliminar:\n\n{resultadoEliminar.Mensaje}",
                                      "Error",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show($"Error inesperado:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        // EVENTOS DEL TEXTBOX DE BÚSQUEDA - ESTUDIANTES
        private void txtBuscarEstudiante_GotFocus(object sender, RoutedEventArgs e)
        {
            txtPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void txtBuscarEstudiante_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarEstudiante.Text))
            {
                txtPlaceholder.Visibility = Visibility.Visible;
            }
        }

        private void txtBuscarEstudiante_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Ocultar placeholder cuando hay texto
            if (!string.IsNullOrWhiteSpace(txtBuscarEstudiante.Text))
            {
                txtPlaceholder.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtPlaceholder.Visibility = Visibility.Visible;
            }

            //Implementar filtro de búsqueda en tiempo real
            string textoBusqueda = txtBuscarEstudiante.Text.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                // Mostrar todos los estudiantes si no hay búsqueda
                CargarEstudiantes();
            }
            else
            {
                // Filtrar estudiantes por nombre, apellido o documento
                try
                {
                    var estudiantesFiltrados = estudiantes.Where(est =>
                        est.Nombres.ToLower().Contains(textoBusqueda) ||
                        est.Apellidos.ToLower().Contains(textoBusqueda) ||
                        est.NombreCompleto.ToLower().Contains(textoBusqueda) ||
                        est.Documento.Contains(textoBusqueda) ||
                        (est.Correo != null && est.Correo.ToLower().Contains(textoBusqueda))
                    ).ToList();

                    dgEstudiantes.ItemsSource = estudiantesFiltrados;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al filtrar: {ex.Message}");
                }
            }
        }
        // MÓDULO: RESERVAS - BÚSQUEDA Y FILTROS

        private void CargarReservas()
        {
            try
            {
                this.Cursor = Cursors.Wait;

                var resultado = reservaService.ObtenerTodos();

                if (resultado.Exito)
                {
                    if (resultado.DataList != null && resultado.DataList.Count > 0)
                    {
                        reservas = new ObservableCollection<Reserva>(resultado.DataList);

                        // Aplicar filtros actuales si existen
                        AplicarFiltrosReservas();

                        Console.WriteLine($"Se cargaron {reservas.Count} reservas");
                    }
                    else
                    {
                        reservas = new ObservableCollection<Reserva>();

                        // Validar que los controles estén inicializados
                        if (dgTodasReservas != null)
                            dgTodasReservas.ItemsSource = reservas;

                        if (txtTotalReservas != null)
                            txtTotalReservas.Text = "Total: 0 reservas";

                        MessageBox.Show("No hay reservas registradas en el sistema.",
                                      "Información",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show($"Error al cargar reservas:\n\n{resultado.Mensaje}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);

                    reservas = new ObservableCollection<Reserva>();

                    // Validar que los controles estén inicializados
                    if (dgTodasReservas != null)
                        dgTodasReservas.ItemsSource = reservas;

                    if (txtTotalReservas != null)
                        txtTotalReservas.Text = "Total: 0 reservas";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al cargar reservas:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);

                reservas = new ObservableCollection<Reserva>();

                // Validar que los controles estén inicializados
                if (dgTodasReservas != null)
                    dgTodasReservas.ItemsSource = reservas;

                if (txtTotalReservas != null)
                    txtTotalReservas.Text = "Total: 0 reservas";
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void AplicarFiltrosReservas()
        {
            // Validar que los controles estén inicializados
            if (dgTodasReservas == null || txtTotalReservas == null)
                return;

            if (reservas == null || reservas.Count == 0)
            {
                dgTodasReservas.ItemsSource = null;
                txtTotalReservas.Text = "Total: 0 reservas";
                return;
            }

            IEnumerable<Reserva> reservasFiltradas = reservas;

            // Filtro por búsqueda de texto
            string textoBusqueda = txtBuscarReserva?.Text?.ToLower().Trim();
            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                reservasFiltradas = reservasFiltradas.Where(r =>
                    r.IdReserva.ToString().Contains(textoBusqueda) ||
                    r.IdEstudiante.ToString().Contains(textoBusqueda) ||
                    (r.NombreEstudiante != null && r.NombreEstudiante.ToLower().Contains(textoBusqueda)) ||
                    (r.DocumentoEstudiante != null && r.DocumentoEstudiante.Contains(textoBusqueda)) ||
                    (r.Estado != null && r.Estado.ToLower().Contains(textoBusqueda))
                );
            }

            // Filtro por fecha
            if (dpFechaReserva?.SelectedDate.HasValue == true)
            {
                DateTime fechaSeleccionada = dpFechaReserva.SelectedDate.Value.Date;
                reservasFiltradas = reservasFiltradas.Where(r =>
                    r.FechaReserva.Date == fechaSeleccionada
                );
            }

            // Filtro por estado
            if (cmbEstadoReserva?.SelectedItem != null)
            {
                ComboBoxItem itemSeleccionado = cmbEstadoReserva.SelectedItem as ComboBoxItem;
                string estadoSeleccionado = itemSeleccionado?.Content?.ToString();

                if (!string.IsNullOrEmpty(estadoSeleccionado) && estadoSeleccionado != "Todos los estados")
                {
                    reservasFiltradas = reservasFiltradas.Where(r =>
                        r.Estado == estadoSeleccionado
                    );
                }
            }

            var listaFiltrada = reservasFiltradas.ToList();
            dgTodasReservas.ItemsSource = listaFiltrada;
            txtTotalReservas.Text = $"Total: {listaFiltrada.Count} reservas";
        }

        private void BtnCambiarEstadoReserva_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                // Obtener el nuevo estado desde el Tag del botón
                string nuevoEstado = btn.Tag?.ToString();
                if (string.IsNullOrEmpty(nuevoEstado))
                {
                    MessageBox.Show("Error al identificar el estado.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    return;
                }

                // Obtener la reserva del DataContext
                var reserva = btn.DataContext as Reserva;

                if (reserva == null)
                {
                    MessageBox.Show("No se pudo obtener la reserva seleccionada.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // Si ya está en ese estado, no hacer nada
                if (reserva.Estado == nuevoEstado)
                {
                    MessageBox.Show($"La reserva ya está en estado {nuevoEstado}.",
                                  "Información",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                    return;
                }

                // Validaciones especiales según el estado
                if (nuevoEstado == "Usado" && reserva.Estado == "Cancelado")
                {
                    MessageBox.Show("No se puede marcar como usada una reserva cancelada.",
                                  "Advertencia",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                if (nuevoEstado == "Cancelado" && reserva.Estado == "Usado")
                {
                    MessageBox.Show("No se puede cancelar una reserva que ya fue usada.",
                                  "Advertencia",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // Confirmar el cambio de estado
                string mensaje = $"¿Estás seguro que deseas cambiar el estado de la reserva?\n\n" +
                                $"Estado actual: {reserva.EstadoDisplay}\n" +
                                $"Nuevo estado: {nuevoEstado}\n\n" +
                                $"ID Reserva: {reserva.IdReserva}\n" +
                                $"Estudiante: {reserva.NombreEstudiante}";

                var result = MessageBox.Show(mensaje,
                                            "Confirmar Cambio de Estado",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    this.Cursor = Cursors.Wait;

                    // Crear objeto Reserva con los datos necesarios para actualizar
                    var reservaActualizar = new Reserva
                    {
                        IdReserva = reserva.IdReserva,
                        Estado = nuevoEstado
                    };

                    // Llamar al servicio de reservas (NO de compras)
                    var resultadoActualizar = reservaService.Actualizar(reservaActualizar);

                    this.Cursor = Cursors.Arrow;

                    if (resultadoActualizar.Exito)
                    {
                        // Actualizar el objeto en memoria
                        reserva.Estado = nuevoEstado;

                        // Refrescar el DataGrid
                        dgTodasReservas.Items.Refresh();

                        MessageBox.Show($"Estado actualizado exitosamente a: {nuevoEstado}",
                                      "Éxito",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);

                        // Actualizar también el dashboard si está visible
                        if (panelDashboard.Visibility == Visibility.Visible)
                        {
                            CargarUltimasReservas();
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Error al actualizar el estado:\n\n{resultadoActualizar.Mensaje}",
                                      "Error",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show($"Error al cambiar el estado:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }


        private void TxtBuscarReserva_GotFocus(object sender, RoutedEventArgs e)
        {
            txtPlaceholderReserva.Visibility = Visibility.Collapsed;
        }

        private void TxtBuscarReserva_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarReserva.Text))
            {
                txtPlaceholderReserva.Visibility = Visibility.Visible;
            }
        }

        private void TxtBuscarReserva_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Validar que el control del placeholder esté inicializado
            if (txtPlaceholderReserva != null)
            {
                // Controlar visibilidad del placeholder
                if (!string.IsNullOrWhiteSpace(txtBuscarReserva.Text))
                {
                    txtPlaceholderReserva.Visibility = Visibility.Collapsed;
                }
                else
                {
                    txtPlaceholderReserva.Visibility = Visibility.Visible;
                }
            }

            // Aplicar filtros en tiempo real
            AplicarFiltrosReservas();
        }

        private void DpFechaReserva_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            // Aplicar filtros cuando cambia la fecha
            AplicarFiltrosReservas();
        }

        private void CmbEstadoReserva_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Aplicar filtros cuando cambia el estado
            AplicarFiltrosReservas();
        }

        // Método auxiliar para limpiar todos los filtros
        private void LimpiarFiltrosReservas()
        {
            // Validar controles antes de limpiar
            if (txtBuscarReserva != null)
                txtBuscarReserva.Text = string.Empty;

            if (dpFechaReserva != null)
                dpFechaReserva.SelectedDate = null;

            if (cmbEstadoReserva != null)
                cmbEstadoReserva.SelectedIndex = 0; // "Todos los estados"

            AplicarFiltrosReservas();
        }

        // Opcional: Botón para limpiar filtros
        private void BtnLimpiarFiltrosReservas_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFiltrosReservas();

            MessageBox.Show("Filtros limpiados correctamente.",
                          "Información",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        // MÓDULO: COMPRAS

        private void CargarCompras()
        {
            try
            {
                this.Cursor = Cursors.Wait;

                var resultado = detalleCompraService.ObtenerTodos();

                if (resultado.Exito)
                {
                    if (resultado.DataList != null && resultado.DataList.Count > 0)
                    {
                        compras = new ObservableCollection<DetalleCompra>(resultado.DataList);

                        // Aplicar filtros actuales si existen
                        AplicarFiltrosCompras();

                        // Actualizar métricas
                        CargarMetricasCompras();

                        Console.WriteLine($"Se cargaron {compras.Count} compras");
                    }
                    else
                    {
                        compras = new ObservableCollection<DetalleCompra>();

                        if (dgTodasCompras != null)
                            dgTodasCompras.ItemsSource = compras;

                        if (txtTotalCompras != null)
                            txtTotalCompras.Text = "Total: 0 compras";

                        CargarMetricasCompras();

                        MessageBox.Show("No hay compras registradas en el sistema.",
                                      "Información",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show($"Error al cargar compras:\n\n{resultado.Mensaje}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);

                    compras = new ObservableCollection<DetalleCompra>();

                    if (dgTodasCompras != null)
                        dgTodasCompras.ItemsSource = compras;

                    if (txtTotalCompras != null)
                        txtTotalCompras.Text = "Total: 0 compras";

                    CargarMetricasCompras();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al cargar compras:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);

                compras = new ObservableCollection<DetalleCompra>();

                if (dgTodasCompras != null)
                    dgTodasCompras.ItemsSource = compras;

                if (txtTotalCompras != null)
                    txtTotalCompras.Text = "Total: 0 compras";
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void AplicarFiltrosCompras()
        {
            if (dgTodasCompras == null || txtTotalCompras == null)
                return;

            if (compras == null || compras.Count == 0)
            {
                dgTodasCompras.ItemsSource = null;
                txtTotalCompras.Text = "Total: 0 compras";
                return;
            }

            IEnumerable<DetalleCompra> comprasFiltradas = compras;

            // Filtro por búsqueda de texto
            string textoBusqueda = txtBuscarCompra?.Text?.ToLower().Trim();
            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                comprasFiltradas = comprasFiltradas.Where(c =>
                    c.CodigoCompra.ToString().Contains(textoBusqueda) ||
                    (c.NombreEstudiante != null && c.NombreEstudiante.ToLower().Contains(textoBusqueda)) ||
                    (c.DocumentoEstudiante != null && c.DocumentoEstudiante.Contains(textoBusqueda)) ||
                    (c.EstadoFactura != null && c.EstadoFactura.ToLower().Contains(textoBusqueda))
                );
            }

            // Filtro por fecha
            if (dpFechaCompra?.SelectedDate.HasValue == true)
            {
                DateTime fechaSeleccionada = dpFechaCompra.SelectedDate.Value.Date;
                comprasFiltradas = comprasFiltradas.Where(c =>
                    c.FechaCompra.Date == fechaSeleccionada
                );
            }

            // Filtro por estado de factura
            if (cmbEstadoFactura?.SelectedItem != null)
            {
                ComboBoxItem itemSeleccionado = cmbEstadoFactura.SelectedItem as ComboBoxItem;
                string estadoSeleccionado = itemSeleccionado?.Content?.ToString();

                if (!string.IsNullOrEmpty(estadoSeleccionado) && estadoSeleccionado != "Todos los estados")
                {
                    comprasFiltradas = comprasFiltradas.Where(c =>
                        c.EstadoFactura.Equals(estadoSeleccionado, StringComparison.OrdinalIgnoreCase)
                    );
                }
            }

            var listaFiltrada = comprasFiltradas.ToList();
            dgTodasCompras.ItemsSource = listaFiltrada;
            txtTotalCompras.Text = $"Total: {listaFiltrada.Count} compras";
        }


        private void CargarMetricasCompras()
        {
            try
            {
                if (compras == null || compras.Count == 0)
                {
                    txtTotalComprasMetrica.Text = "0";
                    txtComprasPagadas.Text = "0";
                    txtComprasPendientes.Text = "0";
                    return;
                }

                // Total de compras
                txtTotalComprasMetrica.Text = compras.Count.ToString();

                // Compras pagadas
                int pagadas = compras.Count(c => c.EsPagada);
                txtComprasPagadas.Text = pagadas.ToString();

                // Compras pendientes
                int pendientes = compras.Count(c => c.EsPendiente);
                txtComprasPendientes.Text = pendientes.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar métricas de compras: {ex.Message}");
                txtTotalComprasMetrica.Text = "0";
                txtComprasPagadas.Text = "0";
                txtComprasPendientes.Text = "0";
            }
        }

        private void BtnCambiarEstadoCompra_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                // Obtener el nuevo estado desde el Tag del botón
                string nuevoEstado = btn.Tag?.ToString();
                if (string.IsNullOrEmpty(nuevoEstado))
                {
                    MessageBox.Show("Error al identificar el estado.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    return;
                }

                // Obtener la compra del DataContext
                var compra = btn.DataContext as DetalleCompra;

                if (compra == null)
                {
                    MessageBox.Show("No se pudo obtener la compra seleccionada.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // Si ya está en ese estado, no hacer nada
                if (compra.EstadoFactura == nuevoEstado)
                {
                    return;
                }

                // Validaciones especiales según el estado
                if (nuevoEstado == "Pagado" && compra.EsPagada)
                {
                    MessageBox.Show("Esta compra ya está marcada como pagada.",
                                  "Información",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                    return;
                }

                if (nuevoEstado == "Cancelado" && compra.EsPagada)
                {
                    MessageBox.Show("No se puede cancelar una compra que ya ha sido pagada.",
                                  "Advertencia",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // Confirmar el cambio de estado
                string mensaje = $"¿Estás seguro que deseas cambiar el estado de la compra?\n\n" +
                                $"Estado actual: {compra.EstadoFacturaDisplay}\n" +
                                $"Nuevo estado: {nuevoEstado}\n\n" +
                                $"Código: {compra.CodigoCompra}\n" +
                                $"Estudiante: {compra.NombreEstudiante}\n" +
                                $"Monto: {compra.MontoTotalFormateado}";

                var result = MessageBox.Show(mensaje,
                                            "Confirmar Cambio de Estado",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    this.Cursor = Cursors.Wait;

                    // Crear objeto con los datos necesarios para actualizar
                    var compraActualizar = new DetalleCompra
                    {
                        CodigoCompra = compra.CodigoCompra,
                        IdEstudiante = compra.IdEstudiante,
                        CantidadAlmuerzo = compra.CantidadAlmuerzo,
                        PrecioUnitario = compra.PrecioUnitario,
                        MontoTotal = compra.MontoTotal,
                        EstadoFactura = nuevoEstado
                    };

                    // Llamar al servicio
                    var resultadoActualizar = detalleCompraService.Actualizar(compraActualizar);

                    this.Cursor = Cursors.Arrow;

                    if (resultadoActualizar.Exito)
                    {
                        // Actualizar el objeto en memoria
                        compra.EstadoFactura = nuevoEstado;

                        // Refrescar el DataGrid
                        dgTodasCompras.Items.Refresh();

                        // Actualizar métricas
                        CargarMetricasCompras();

                        MessageBox.Show($"Estado actualizado exitosamente a: {nuevoEstado}",
                                      "Éxito",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Error al actualizar el estado:\n\n{resultadoActualizar.Mensaje}",
                                      "Error",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show($"Error al cambiar el estado:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }


        private void BtnVerDetalleCompra_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                var compra = btn.DataContext as DetalleCompra;

                if (compra != null)
                {
                    string detalle = $"=== DETALLE DE LA COMPRA ===\n\n" +
                                   $"Código: {compra.CodigoCompra}\n" +
                                   $"Estudiante: {compra.NombreEstudiante}\n" +
                                   $"Documento: {compra.DocumentoEstudiante}\n" +
                                   $"Fecha: {compra.FechaCompraFormateada}\n" +
                                   $"Cantidad: {compra.CantidadAlmuerzo} almuerzo(s)\n" +
                                   $"Precio Unitario: {compra.PrecioUnitarioFormateado}\n" +
                                   $"Monto Total: {compra.MontoTotalFormateado}\n" +
                                   $"Estado: {compra.EstadoFacturaDisplay}";

                    MessageBox.Show(detalle,
                                  "Detalle de Compra",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ver detalle:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void BtnEliminarCompra_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                var compra = btn.DataContext as DetalleCompra;

                if (compra == null)
                {
                    MessageBox.Show("No se pudo obtener la compra seleccionada.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // No permitir eliminar compras pagadas
                if (compra.EsPagada)
                {
                    MessageBox.Show("No se puede eliminar una compra que ya ha sido pagada.",
                                  "Advertencia",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // Confirmar eliminación
                var result = MessageBox.Show(
                    $"¿Estás seguro que deseas eliminar esta compra?\n\n" +
                    $"Código: {compra.CodigoCompra}\n" +
                    $"Estudiante: {compra.NombreEstudiante}\n" +
                    $"Monto: {compra.MontoTotalFormateado}\n\n" +
                    "Esta acción no se puede deshacer.",
                    "Confirmar Eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    this.Cursor = Cursors.Wait;

                    var resultadoEliminar = detalleCompraService.Eliminar(compra.CodigoCompra);

                    this.Cursor = Cursors.Arrow;

                    if (resultadoEliminar.Exito)
                    {
                        MessageBox.Show("Compra eliminada exitosamente.",
                                      "Éxito",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);

                        CargarCompras();
                    }
                    else
                    {
                        MessageBox.Show($"Error al eliminar:\n\n{resultadoEliminar.Mensaje}",
                                      "Error",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show($"Error inesperado:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void TxtBuscarCompra_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtPlaceholderCompra != null)
                txtPlaceholderCompra.Visibility = Visibility.Collapsed;
        }

        private void TxtBuscarCompra_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtPlaceholderCompra != null && string.IsNullOrWhiteSpace(txtBuscarCompra?.Text))
            {
                txtPlaceholderCompra.Visibility = Visibility.Visible;
            }
        }

        private void TxtBuscarCompra_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtPlaceholderCompra != null)
            {
                if (!string.IsNullOrWhiteSpace(txtBuscarCompra?.Text))
                {
                    txtPlaceholderCompra.Visibility = Visibility.Collapsed;
                }
                else
                {
                    txtPlaceholderCompra.Visibility = Visibility.Visible;
                }
            }

            AplicarFiltrosCompras();
        }

        private void DpFechaCompra_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltrosCompras();
        }

        private void CmbEstadoFactura_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltrosCompras();
        }

        private void LimpiarFiltrosCompras()
        {
            if (txtBuscarCompra != null)
                txtBuscarCompra.Text = string.Empty;

            if (dpFechaCompra != null)
                dpFechaCompra.SelectedDate = null;

            if (cmbEstadoFactura != null)
                cmbEstadoFactura.SelectedIndex = 0; // "Todos los estados"

            AplicarFiltrosCompras();
        }

        private void BtnLimpiarFiltrosCompras_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFiltrosCompras();

            MessageBox.Show("Filtros limpiados correctamente.",
                          "Información",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }



        // MÉTODOS AUXILIARES

        private void ActualizarTodasLasVistas()
        {
            CargarUltimasReservas();
            CargarMetricasDashboard();

            if (panelEstudiantes.Visibility == Visibility.Visible)
                CargarEstudiantes();

            if (PanelReservas.Visibility == Visibility.Visible)
                CargarReservas();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            timer?.Stop();

            // ⬇️ NUEVO: Detener bot al cerrar la aplicación
            telegramBot?.DetenerBot();
        }
    }
}