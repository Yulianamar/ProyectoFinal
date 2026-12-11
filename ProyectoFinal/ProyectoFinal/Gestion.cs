/*
 * Creado por SharpDevelop.
 * Usuario: guzma
 * Fecha: 09/12/2026
 * Hora: 06:07 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace ProyectoFinal
{
    public partial class Gestion : Form
    {
        string ruta;
        string cadenaConexion;

        public Gestion()
        {
            InitializeComponent();

            ruta = Path.Combine(Application.StartupPath, "ProyectoFinal.mdb");
            cadenaConexion = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + ruta + ";";

            CargarDatos();
        }

        private void CargarDatos()
        {
            using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM BaseDatos";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);
                    dgvAlumnos.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la conexion con la base de datos:\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void BtnEliminarClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Selecciona un registro de la tabla primero",
            	                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Seguro que deseas eliminar este registro?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.No)
                return;

            using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM [BaseDatos] WHERE [Id] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtID.Text));
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Registro eliminado correctamente", "Exito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LimpiarCampos();
                        CargarDatos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void DgvAlumnosCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow registro = dgvAlumnos.Rows[e.RowIndex];

                txtID.Text = Convert.ToString(registro.Cells["Id"].Value);
                txtNombre.Text = Convert.ToString(registro.Cells["Usuario"].Value);
                txtApellidos.Text = Convert.ToString(registro.Cells["Contraseña"].Value);
                txtEspecialidad.Text = Convert.ToString(registro.Cells["Especialidad"].Value);
            }
        }

        private void LimpiarCampos()
        {
            txtID.Clear();
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEspecialidad.Clear();
            txtContraseña.Clear();

            txtNombre.Focus();
        }

        void BtnLimpiarClick(object sender, EventArgs e)
        {
            LimpiarCampos();
            CargarDatos();
        }
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                MessageBox.Show("Completa todos los campos", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO [BaseDatos] ([Usuario], [Contraseña], [Especialidad]) VALUES (?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Usuario", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Contraseña", txtApellidos.Text.Trim());
                        cmd.Parameters.AddWithValue("@Especialidad", txtEspecialidad.Text.Trim());

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Usuario registrado correctamente", "Exito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LimpiarCampos();
                        CargarDatos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
		}
		
		void BtnModificarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Selecciona un registro de la tabla primero", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrEmpty(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                MessageBox.Show("Completa todos los campos", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                   string query = "UPDATE [BaseDatos] SET [Usuario] = ?, [Contraseña] = ?, [Especialidad] = ? WHERE [Id] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Usuario", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Contraseña", txtApellidos.Text.Trim());
                        cmd.Parameters.AddWithValue("@Especialidad", txtEspecialidad.Text.Trim());
                        cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtID.Text));

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Registro actualizado correctamente", "Exito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LimpiarCampos();
                        CargarDatos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
		}
		
		void BtnBuscarClick(object sender, EventArgs e)
		{
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM BaseDatos WHERE Id = " + txtID.Text + ";";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);
                    dgvAlumnos.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la conexion con la base de datos:\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
		}
    }
}
