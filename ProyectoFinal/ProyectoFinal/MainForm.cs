/*
  * Creado por SharpDevelop.
  * Usuario: guzma
  * Fecha: 09/12/2026
  * Hora: 05:18 p. m.
  * 
  * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
  */
using System;
using System.Data;
using System.IO;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoFinal
{
    public partial class MainForm : Form
    {
        private string cadenaConexion =  @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Path.Combine(Application.StartupPath, "ProyectoFinal.mdb") + ";";

        public MainForm()
        {
            InitializeComponent();
            txtContraseña.UseSystemPasswordChar = true;
        }

        void BtnIngresarClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("Por favor, ingresa tu usuario y contraseña.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT COUNT(*) FROM [BaseDatos] WHERE [Usuario] = ? AND [Contraseña] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
                        cmd.Parameters.AddWithValue("@Contraseña", txtContraseña.Text.Trim());

                        int coincidencias = Convert.ToInt32(cmd.ExecuteScalar());

                        if (coincidencias > 0)
                        {
                            MessageBox.Show("Bienvenido al sistema, " + txtUsuario.Text,
                                "Acceso correcto", MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            this.Hide();

                            Contenedor f = new Contenedor();
                            f.ShowDialog();

                            txtContraseña.Clear();
                            this.Show();
                        }
                        else
                        {
                            MessageBox.Show("El usuario o la contraseña son incorrectos.",
                                "Error de acceso", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            txtContraseña.Clear();
                            txtUsuario.Focus();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la conexion con la base de datos:\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
		
		void BtnSalirClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
    }
}
