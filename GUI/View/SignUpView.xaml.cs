using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ENTITY;
using BLL;

namespace GUI.View
{

    public partial class SignUpView : Window
    {
        private EstudianteService estudianteService;

        public SignUpView()
        {
            InitializeComponent();
            estudianteService = new EstudianteService();
        }

        // Permitir mover la ventana
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Evitar que el drag interfiera con los controles del formulario
        }

        // Cerrar ventana
        private void CloseWindow_Click(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        // Minimizar ventana
        private void MinimizeWindow_Click(object sender, MouseButtonEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        // Botón de registro
        private void SignUp_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validaciones básicas de interfaz (campos vacíos)
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Por favor ingresa tu nombre", "Validación",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtApellido.Text))
                {
                    MessageBox.Show("Por favor ingresa tu apellido", "Validación",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtApellido.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCarnet.Text))
                {
                    MessageBox.Show("Por favor ingresa tu documento", "Validación",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtCarnet.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCorreo.Text))
                {
                    MessageBox.Show("Por favor ingresa tu correo", "Validación",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtCorreo.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCarrera.Text))
                {
                    MessageBox.Show("Por favor ingresa tu carrera", "Validación",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtCarrera.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTelefono.Text))
                {
                    MessageBox.Show("Por favor ingresa tu teléfono", "Validación",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtTelefono.Focus();
                    return;
                }

                var estudiante = new Estudiante
                {
                    Nombres = txtNombre.Text.Trim(),
                    Apellidos = txtApellido.Text.Trim(),
                    Documento = txtCarnet.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Carrera = txtCarrera.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    TipoDocumento = "CC",
                    Estado = "Activo"
                };

                // Mostrar indicador de carga
                this.Cursor = Cursors.Wait;

                Response<Estudiante> resultado = estudianteService.Insertar(estudiante);

                // Restaurar cursor
                this.Cursor = Cursors.Arrow;

                // Verificar el resultado
                if (resultado.Exito)
                {
                    // Registro exitoso
                    MessageBox.Show(
                        "¡Registro exitoso!\n\n" +
                        "Nombre: " + resultado.Data.NombreCompleto + "\n" +
                        "Apellido: " + resultado.Data.Apellidos + "\n" +
                        "Carrera: " + resultado.Data.Carrera + "\n" +
                        "Correo: " + resultado.Data.Correo + "\n" +
                        "Teléfono: " + resultado.Data.Telefono + "\n\n" +
                        "Ahora serás redirigido al Bot de Telegram para continuar con tu registro.",
                        "Registro Completado",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    //  bot de Telegram

                    LimpiarFormulario();
                }
                else
                {
                    //Error en el registro
                    MessageBox.Show(
                        resultado.Mensaje,
                        "Error en el Registro",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;

                MessageBox.Show(
                    "Ocurrió un error inesperado:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Botón cancelar
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "¿Estás seguro que deseas cancelar el registro?\n\nSe perderán todos los datos ingresados.",
                "Confirmar Cancelación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }

        // Botón flecha (navegar al login)
        private void NavigateToLogin_Click(object sender, RoutedEventArgs e)
        {
            LoginView loginView = new LoginView();
            loginView.Show();
            this.Close();
        }

        // Método auxiliar para limpiar el formulario
        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtCarnet.Clear();
            txtCorreo.Clear();
            txtCarrera.Clear();
            txtTelefono.Clear();
            txtNombre.Focus();
        }
    }
}