using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SistemaBeca
{
    public partial class FrmRegistroAspirante : Form
    {
        private readonly DbHelper _db = new DbHelper();

        public FrmRegistroAspirante()
        {
            InitializeComponent();
        }

        // -----------------------------------------------------------
        // Al abrir el formulario: cargar el combo desde la BD
        // -----------------------------------------------------------
        private void FrmRegistroAspirante_Load(object sender, EventArgs e)
        {
            CargarTiposBeca();
            ActualizarEstadoConexion();
        }

        private void CargarTiposBeca()
        {
            try
            {
                DataTable tabla = _db.ObtenerTiposBecaActivos();

                tabla.Columns.Add("texto", typeof(string));
                foreach (DataRow fila in tabla.Rows)
                {
                    fila["texto"] = $"{fila["nombre"]} — ${Convert.ToDecimal(fila["monto_mensual"]):0.00}/mes";
                }

                cmbTipoBeca.DataSource = tabla;
                cmbTipoBeca.DisplayMember = "texto";
                cmbTipoBeca.ValueMember = "id_tipo";
                cmbTipoBeca.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los tipos de beca. Verifica la conexión a la base de datos.\n\nDetalle: " + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoConexion()
        {
            bool conectado = _db.ProbarConexion();
            lblEstadoConexion.Text = conectado ? "Conectado a: SisBecas_DB" : "Sin conexión";
        }

        // -----------------------------------------------------------
        // Botón Guardar: valida todo y luego inserta
        // -----------------------------------------------------------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            List<string> errores = ValidarFormulario();

            if (errores.Count > 0)
            {
                MessageBox.Show(
                    "Corrige los siguientes campos:\n\n- " + string.Join("\n- ", errores),
                    "Campos inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                char sexo = rbFemenino.Checked ? 'F' : 'M';

                int idGenerado = _db.InsertarAspirante(
                    txtDui.Text.Trim(),
                    txtNombres.Text.Trim(),
                    txtApellidos.Text.Trim(),
                    dtpNacimiento.Value.Date,
                    sexo,
                    txtTelefono.Text.Trim(),
                    txtCorreo.Text.Trim(),
                    txtInstitucion.Text.Trim(),
                    txtPromedio.Value,
                    txtIngreso.Value,
                    (int)cmbTipoBeca.SelectedValue);

                MessageBox.Show(
                    $"Aspirante registrado correctamente.\nID asignado: {idGenerado}",
                    "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show(
                    "Ya existe un aspirante con ese DUI.",
                    "DUI ya registrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error al guardar el registro. Intenta de nuevo.\n\nDetalle técnico: " + ex.Message,
                    "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ActualizarEstadoConexion();
            }
        }

        // -----------------------------------------------------------
        // Validaciones (todas en un solo método para que sea fácil de leer)
        // -----------------------------------------------------------
        private List<string> ValidarFormulario()
        {
            var errores = new List<string>();

            if (string.IsNullOrWhiteSpace(txtDui.Text))
                errores.Add("DUI es obligatorio.");
            else if (!Regex.IsMatch(txtDui.Text.Trim(), @"^\d{8}-\d$"))
                errores.Add("DUI debe tener el formato 00000000-0.");

            if (string.IsNullOrWhiteSpace(txtNombres.Text))
                errores.Add("Nombres es obligatorio.");

            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
                errores.Add("Apellidos es obligatorio.");

            int edad = CalcularEdad(dtpNacimiento.Value);
            if (edad < 15 || edad > 30)
                errores.Add("La edad debe estar entre 15 y 30 años (edad actual: " + edad + ").");

            if (!rbFemenino.Checked && !rbMasculino.Checked)
                errores.Add("Debes seleccionar el sexo.");

            string telefono = txtTelefono.Text.Trim();
            if (string.IsNullOrWhiteSpace(telefono) || telefono.Contains("_"))
                errores.Add("Teléfono es obligatorio.");
            else if (!Regex.IsMatch(telefono, @"^[67]\d{3}-\d{4}$"))
                errores.Add("Teléfono debe iniciar con 6 o 7 y tener el formato 0000-0000.");

            if (!string.IsNullOrWhiteSpace(txtCorreo.Text) &&
                !Regex.IsMatch(txtCorreo.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errores.Add("Correo electrónico no tiene un formato válido.");

            if (string.IsNullOrWhiteSpace(txtInstitucion.Text) || txtInstitucion.Text.Trim().Length < 5)
                errores.Add("Institución es obligatoria (mínimo 5 caracteres).");

            if (txtPromedio.Value < 6.00M || txtPromedio.Value > 10.00M)
                errores.Add("Promedio debe estar entre 6.00 y 10.00.");

            if (txtIngreso.Value < 0)
                errores.Add("Ingreso familiar no puede ser negativo.");

            if (cmbTipoBeca.SelectedIndex < 0)
                errores.Add("Debes seleccionar un tipo de beca.");

            return errores;
        }

        private int CalcularEdad(DateTime fechaNacimiento)
        {
            int edad = DateTime.Today.Year - fechaNacimiento.Year;
            if (fechaNacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;
            return edad;
        }

        // -----------------------------------------------------------
        // Botón Limpiar: resetea todos los controles sin tocar la BD
        // -----------------------------------------------------------
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtDui.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            dtpNacimiento.Value = DateTime.Today;
            rbFemenino.Checked = true;
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtInstitucion.Clear();
            txtPromedio.Value = txtPromedio.Minimum;
            txtIngreso.Value = txtIngreso.Minimum;
            if (cmbTipoBeca.Items.Count > 0) cmbTipoBeca.SelectedIndex = -1;
            txtDui.Focus();
        }

        // -----------------------------------------------------------
        // Botón Cancelar: pregunta confirmación y cierra
        // -----------------------------------------------------------
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas cerrar el formulario? Se perderán los datos no guardados.",
                "Confirmar cierre", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes) this.Close();
        }
    }
}
