using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SistemaBeca
{
    /// <summary>
    /// Clase que concentra todo el acceso a la base de datos.
    /// Ninguna otra clase abre conexiones directamente: siempre pasa por aquí.
    /// </summary>
    public class DbHelper
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["SisBecasConnection"].ConnectionString;

        /// <summary>
        /// Trae los tipos de beca activos, listos para llenar el ComboBox.
        /// </summary>
        public DataTable ObtenerTiposBecaActivos()
        {
            var tabla = new DataTable();

            using (var conexion = new SqlConnection(ConnectionString))
            using (var comando = new SqlCommand(
                "SELECT id_tipo, nombre, monto_mensual " +
                "FROM tipos_beca WHERE activo = 1 ORDER BY nombre", conexion))
            {
                conexion.Open();
                using (var adaptador = new SqlDataAdapter(comando))
                {
                    adaptador.Fill(tabla);
                }
            }

            return tabla;
        }

        /// <summary>
        /// Inserta un aspirante nuevo usando SIEMPRE parámetros (nunca concatenación
        /// de strings, para evitar SQL injection). Devuelve el ID generado.
        /// </summary>
        public int InsertarAspirante(
            string dui, string nombres, string apellidos, DateTime fechaNacimiento,
            char sexo, string telefono, string correo, string institucion,
            decimal promedio, decimal ingresoFamiliar, int idTipo)
        {
            const string sql = @"
                INSERT INTO aspirantes
                    (dui, nombres, apellidos, fecha_nacimiento, sexo, telefono,
                     correo, institucion_estudio, promedio, ingreso_familiar, id_tipo, fecha_registro)
                OUTPUT INSERTED.id_aspirante
                VALUES
                    (@dui, @nombres, @apellidos, @fechaNacimiento, @sexo, @telefono,
                     @correo, @institucion, @promedio, @ingresoFamiliar, @idTipo, GETDATE());";

            using (var conexion = new SqlConnection(ConnectionString))
            using (var comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@dui", SqlDbType.VarChar, 10).Value = dui;
                comando.Parameters.Add("@nombres", SqlDbType.VarChar, 60).Value = nombres;
                comando.Parameters.Add("@apellidos", SqlDbType.VarChar, 60).Value = apellidos;
                comando.Parameters.Add("@fechaNacimiento", SqlDbType.Date).Value = fechaNacimiento;
                comando.Parameters.Add("@sexo", SqlDbType.Char, 1).Value = sexo;
                comando.Parameters.Add("@telefono", SqlDbType.VarChar, 9).Value = telefono;
                comando.Parameters.Add("@correo", SqlDbType.VarChar, 80).Value =
                    string.IsNullOrWhiteSpace(correo) ? (object)DBNull.Value : correo;
                comando.Parameters.Add("@institucion", SqlDbType.VarChar, 100).Value = institucion;
                comando.Parameters.Add("@promedio", SqlDbType.Decimal).Value = promedio;
                comando.Parameters.Add("@ingresoFamiliar", SqlDbType.Decimal).Value = ingresoFamiliar;
                comando.Parameters.Add("@idTipo", SqlDbType.Int).Value = idTipo;

                conexion.Open();
                object resultado = comando.ExecuteScalar();
                return Convert.ToInt32(resultado);
            }
        }

        /// <summary>
        /// Prueba simple de conectividad, usada para la barra de estado.
        /// </summary>
        public bool ProbarConexion()
        {
            try
            {
                using (var conexion = new SqlConnection(ConnectionString))
                {
                    conexion.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
