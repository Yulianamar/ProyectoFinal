/*
 * Creado por SharpDevelop.
 * Usuario: guzma
 * Fecha: 09/12/2026
 * Hora: 05:20 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoFinal
{
    /// <summary>
    /// Description of Contenedor.
    /// </summary>
    public partial class Contenedor : Form
    {
        public Contenedor()
        {
            InitializeComponent();

            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
        }

        void AbrirHijo(Form formulario)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                if (hijo.GetType() == formulario.GetType())
                {
                    hijo.Activate();
                    formulario.Dispose();
                    return;
                }
            }

            formulario.MdiParent = this;
            formulario.StartPosition = FormStartPosition.CenterScreen;
            formulario.Show();
        }

        void TolSalirClick(object sender, EventArgs e)
        {
            Application.Exit();
        }

        void TolAcercaDeClick(object sender, EventArgs e)
        {
            AbrirHijo(new AcercaDe());
        }

        void TolCerrarSesionClick(object sender, EventArgs e)
        {
            MainForm principal = new MainForm();
            principal.Show();
            this.Close();
        }
    }
}