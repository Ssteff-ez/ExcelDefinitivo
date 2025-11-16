using BLL;
using ENTITY;
using System;
using System.Windows;
using System.Windows.Input;

namespace GUI.View
{
    public partial class EditarEstudianteView : Window
    {
        private EstudianteService estudianteService;
        private Estudiante estudianteActual;

        public EditarEstudianteView(Estudiante estudiante)
        {
            InitializeComponent();
            estudianteService = new EstudianteService();
            estudianteActual = estudiante;
            CargarDatosEstudiante();
        }

        /// Carga los datos del estudiante en los controles
        private void CargarDatosEstudiante()
        {
            try
            {
                // Cargar tipo de documento
                foreach (var item in cmbTipoDocumento.Items)
                {
                    var comboItem = item as System.Windows.Controls.ComboBoxItem;
                    if (comboItem != null && comboItem.Content.ToString() == estudianteActual.TipoDocumento)
                    {
                        cmbTipoDocumento.SelectedItem = comboItem;
                        break;
                    }
                }

                // Cargar datos
                txtDocumento.Text = estudianteActual.Documento;
                txtNombres.Text = estudianteActual.Nombres;
                txtApellidos.Text = estudianteActual.Apellidos;
                txtCorreo.Text = estudianteActual.Correo;
                txtTelefono.Text = estudianteActual.Telefono;
                txtCarrera.Text = estudianteActual.Carrera;

                // Cargar estado
                foreach (var item in cmbEstado.Items)
                {
                    var comboItem = item as System.Windows.Controls.ComboBoxItem;
                    if (comboItem != null && comboItem.Content.ToString() == estudianteActual.Estado)
                    {
                        cmbEstado.SelectedItem = comboItem;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        /// Valida los campos del formulario
        private bool ValidarCampos()
        {
            // Validar documento
            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                MessageBox.Show("El número de documento es obligatorio.",
                              "Validación",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                txtDocumento.Focus();
                return false;
            }

            // Validar nombres
            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MessageBox.Show("Los nombres son obligatorios.",
                              "Validación",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                txtNombres.Focus();
                return false;
            }

            // Validar apellidos
            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show("Los apellidos son obligatorios.",
                              "Validación",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                txtApellidos.Focus();
                return false;
            }

            // Validar correo
            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MessageBox.Show("El correo electrónico es obligatorio.",
                              "Validación",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                txtCorreo.Focus();
                return false;
            }

            // Validar formato de correo
            if (!txtCorreo.Text.Contains("@") || !txtCorreo.Text.Contains("."))
            {
                MessageBox.Show("El formato del correo electrónico no es válido.",
                              "Validación",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                txtCorreo.Focus();
                return false;
            }

            // Validar carrera
            if (string.IsNullOrWhiteSpace(txtCarrera.Text))
            {
                MessageBox.Show("La carrera es obligatoria.",
                              "Validación",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                txtCarrera.Focus();
                return false;
            }

            return true;
        }

        /// Evento del botón Guardar
        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validar campos
                if (!ValidarCampos())
                    return;

                // Confirmar actualización
                var result = MessageBox.Show(
                    "¿Estás seguro que deseas guardar los cambios?",
                    "Confirmar Actualización",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Mostrar cursor de espera
                    this.Cursor = Cursors.Wait;
                    btnGuardar.IsEnabled = false;

                    // Actualizar datos del estudiante
                    estudianteActual.TipoDocumento = (cmbTipoDocumento.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString();
                    estudianteActual.Documento = txtDocumento.Text.Trim();
                    estudianteActual.Nombres = txtNombres.Text.Trim();
                    estudianteActual.Apellidos = txtApellidos.Text.Trim();
                    estudianteActual.Correo = txtCorreo.Text.Trim();
                    estudianteActual.Telefono = txtTelefono.Text.Trim();
                    estudianteActual.Carrera = txtCarrera.Text.Trim();
                    estudianteActual.Estado = (cmbEstado.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString();

                    // Llamar al servicio para actualizar
                    var resultado = estudianteService.Actualizar(estudianteActual);

                    // Restaurar cursor y botón
                    this.Cursor = Cursors.Arrow;
                    btnGuardar.IsEnabled = true;

                    if (resultado.Exito)
                    {
                        MessageBox.Show("Estudiante actualizado exitosamente.",
                                      "Éxito",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);

                        // Establecer DialogResult para indicar que se guardó
                        this.DialogResult = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show($"Error al actualizar estudiante:\n\n{resultado.Mensaje}",
                                      "Error",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                btnGuardar.IsEnabled = true;

                MessageBox.Show($"Error inesperado:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        /// Evento del botón Cancelar
        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "¿Estás seguro que deseas cancelar?\n\nLos cambios no guardados se perderán.",
                "Confirmar Cancelación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.DialogResult = false;
                this.Close();
            }
        }
    }
}
