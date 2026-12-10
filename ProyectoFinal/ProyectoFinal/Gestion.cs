
/*
 * Created by SharpDevelop.
 * User: Andy
 * Date: 09/12/2026
 * Time: 06:48 p. m.
 *
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoFinal
{
    /// <summary>
    /// Description of Gestion.
    /// </summary>
    public partial class Gestion : Form
    {
        private string cadenaConexion = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=ProyectoFinal.mdb;";

        public Gestion()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT Id, Nombre, Apellidos, Especialidad FROM Alumnos";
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

        void BtnGuardarClick(object sender, EventArgs e)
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
                    string query = "INSERT INTO Alumnos (Nombre, Apellidos, Especialidad) VALUES (?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Apellidos", txtApellidos.Text.Trim());
                        cmd.Parameters.AddWithValue("@Especialidad", txtEspecialidad.Text.Trim());

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Alumno registrado correctamente", "Exito",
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

        void BtnEditarClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Selecciona un alumno de la tabla primero", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
                    string query = "UPDATE Alumnos SET Nombre = ?, Apellidos = ?, Especialidad = ? WHERE Id = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Apellidos", txtApellidos.Text.Trim());
                        cmd.Parameters.AddWithValue("@Especialidad", txtEspecialidad.Text.Trim());
                        cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtID.Text));

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Alumno actualizado correctamente", "Exito",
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

        void BtnEliminarClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Selecciona un alumno de la tabla primero",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Seguro que deseas eliminar este alumno?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.No)
                return;

            using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM Alumnos WHERE Id = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtID.Text));
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Alumno eliminado correctamente", "Exito",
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
                txtNombre.Text = Convert.ToString(registro.Cells["Nombre"].Value);
                txtApellidos.Text = Convert.ToString(registro.Cells["Apellidos"].Value);
                txtEspecialidad.Text = Convert.ToString(registro.Cells["Especialidad"].Value);
            }
        }

        private void LimpiarCampos()
        {
            txtID.Clear();
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEspecialidad.Clear();

            txtID.ReadOnly = true;
            txtNombre.Focus();
        }

        void BtnLimpiarClick(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
