/*
 * Creado por SharpDevelop.
 * Usuario: guzma
 * Fecha: 09/12/2026
 * Hora: 05:20 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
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
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void TolSalirClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void TolAcercaDeClick(object sender, EventArgs e)
		{
			AcercaDe hijo = new AcercaDe();
			hijo.Show();
		}
		
		void TolCerrarSesionClick(object sender, EventArgs e)
		{
			MainForm principal = new MainForm();
			principal.Show();
			this.Close();
		}
	}
}
