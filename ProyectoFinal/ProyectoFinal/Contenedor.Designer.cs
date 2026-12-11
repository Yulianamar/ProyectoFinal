/*
 * Creado por SharpDevelop.
 * Usuario: guzma
 * Fecha: 09/12/2026
 * Hora: 05:20 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace ProyectoFinal
{
	partial class Contenedor
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Contenedor));
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.TolGestion = new System.Windows.Forms.ToolStripButton();
			this.tolAcercaDe = new System.Windows.Forms.ToolStripButton();
			this.tolCerrarSesion = new System.Windows.Forms.ToolStripButton();
			this.tolSalir = new System.Windows.Forms.ToolStripButton();
			this.toolStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// toolStrip1
			// 
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.TolGestion,
									this.tolAcercaDe,
									this.tolCerrarSesion,
									this.tolSalir});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(411, 25);
			this.toolStrip1.TabIndex = 0;
			this.toolStrip1.Text = "Salir ";
			// 
			// TolGestion
			// 
			this.TolGestion.Image = ((System.Drawing.Image)(resources.GetObject("TolGestion.Image")));
			this.TolGestion.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.TolGestion.Name = "TolGestion";
			this.TolGestion.Size = new System.Drawing.Size(67, 22);
			this.TolGestion.Text = "Gestión";
			this.TolGestion.Click += new System.EventHandler(this.TolGestionClick);
			// 
			// tolAcercaDe
			// 
			this.tolAcercaDe.Image = ((System.Drawing.Image)(resources.GetObject("tolAcercaDe.Image")));
			this.tolAcercaDe.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tolAcercaDe.Name = "tolAcercaDe";
			this.tolAcercaDe.Size = new System.Drawing.Size(79, 22);
			this.tolAcercaDe.Text = "Acerca de";
			this.tolAcercaDe.Click += new System.EventHandler(this.TolAcercaDeClick);
			// 
			// tolCerrarSesion
			// 
			this.tolCerrarSesion.Image = ((System.Drawing.Image)(resources.GetObject("tolCerrarSesion.Image")));
			this.tolCerrarSesion.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tolCerrarSesion.Name = "tolCerrarSesion";
			this.tolCerrarSesion.Size = new System.Drawing.Size(95, 22);
			this.tolCerrarSesion.Text = "Cerrar sesión";
			this.tolCerrarSesion.Click += new System.EventHandler(this.TolCerrarSesionClick);
			// 
			// tolSalir
			// 
			this.tolSalir.Image = ((System.Drawing.Image)(resources.GetObject("tolSalir.Image")));
			this.tolSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tolSalir.Name = "tolSalir";
			this.tolSalir.Size = new System.Drawing.Size(49, 22);
			this.tolSalir.Text = "Salir";
			this.tolSalir.Click += new System.EventHandler(this.TolSalirClick);
			// 
			// Contenedor
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(411, 359);
			this.Controls.Add(this.toolStrip1);
			this.IsMdiContainer = true;
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "Contenedor";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Contenedor";
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripButton tolSalir;
		private System.Windows.Forms.ToolStripButton tolCerrarSesion;
		private System.Windows.Forms.ToolStripButton tolAcercaDe;
		private System.Windows.Forms.ToolStripButton TolGestion;
		private System.Windows.Forms.ToolStrip toolStrip1;
		
		void TolGestionClick(object sender, System.EventArgs e)
		{
			AbrirHijo(new  Gestion());
		}
	}
}
