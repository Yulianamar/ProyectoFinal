/*
 * Created by SharpDevelop.
 * User: Andy
 * Date: 09/12/2026
 * Time: 06:48 p. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ProyectoFinal
{
	partial class Gestion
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Gestion));
			this.lblID = new System.Windows.Forms.Label();
			this.lblNombre = new System.Windows.Forms.Label();
			this.lblApellidos = new System.Windows.Forms.Label();
			this.blEspecialidad = new System.Windows.Forms.Label();
			this.txtID = new System.Windows.Forms.TextBox();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.txtApellidos = new System.Windows.Forms.TextBox();
			this.txtEspecialidad = new System.Windows.Forms.TextBox();
			this.btnAgregar = new System.Windows.Forms.Button();
			this.btnModificar = new System.Windows.Forms.Button();
			this.btnEliminar = new System.Windows.Forms.Button();
			this.btnLimpiar = new System.Windows.Forms.Button();
			this.dgvAlumnos = new System.Windows.Forms.DataGridView();
			this.lblContraseña = new System.Windows.Forms.Label();
			this.txtContraseña = new System.Windows.Forms.TextBox();
			this.btnBuscar = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dgvAlumnos)).BeginInit();
			this.SuspendLayout();
			// 
			// lblID
			// 
			this.lblID.Location = new System.Drawing.Point(16, 11);
			this.lblID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblID.Name = "lblID";
			this.lblID.Size = new System.Drawing.Size(133, 28);
			this.lblID.TabIndex = 0;
			this.lblID.Text = "ID:";
			// 
			// lblNombre
			// 
			this.lblNombre.Location = new System.Drawing.Point(16, 39);
			this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(133, 28);
			this.lblNombre.TabIndex = 1;
			this.lblNombre.Text = "Nombre:";
			// 
			// lblApellidos
			// 
			this.lblApellidos.Location = new System.Drawing.Point(16, 68);
			this.lblApellidos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblApellidos.Name = "lblApellidos";
			this.lblApellidos.Size = new System.Drawing.Size(133, 28);
			this.lblApellidos.TabIndex = 2;
			this.lblApellidos.Text = "Apellidos:";
			// 
			// blEspecialidad
			// 
			this.blEspecialidad.Location = new System.Drawing.Point(16, 96);
			this.blEspecialidad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.blEspecialidad.Name = "blEspecialidad";
			this.blEspecialidad.Size = new System.Drawing.Size(133, 28);
			this.blEspecialidad.TabIndex = 3;
			this.blEspecialidad.Text = "Especialidad:";
			// 
			// txtID
			// 
			this.txtID.BackColor = System.Drawing.Color.Silver;
			this.txtID.Location = new System.Drawing.Point(157, 11);
			this.txtID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtID.Multiline = true;
			this.txtID.Name = "txtID";
			this.txtID.Size = new System.Drawing.Size(188, 27);
			this.txtID.TabIndex = 4;
			// 
			// txtNombre
			// 
			this.txtNombre.BackColor = System.Drawing.Color.Silver;
			this.txtNombre.Location = new System.Drawing.Point(157, 39);
			this.txtNombre.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtNombre.Multiline = true;
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(188, 27);
			this.txtNombre.TabIndex = 5;
			// 
			// txtApellidos
			// 
			this.txtApellidos.BackColor = System.Drawing.Color.Silver;
			this.txtApellidos.Location = new System.Drawing.Point(157, 68);
			this.txtApellidos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtApellidos.Multiline = true;
			this.txtApellidos.Name = "txtApellidos";
			this.txtApellidos.Size = new System.Drawing.Size(188, 27);
			this.txtApellidos.TabIndex = 6;
			// 
			// txtEspecialidad
			// 
			this.txtEspecialidad.BackColor = System.Drawing.Color.Silver;
			this.txtEspecialidad.Location = new System.Drawing.Point(157, 96);
			this.txtEspecialidad.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtEspecialidad.Multiline = true;
			this.txtEspecialidad.Name = "txtEspecialidad";
			this.txtEspecialidad.Size = new System.Drawing.Size(188, 27);
			this.txtEspecialidad.TabIndex = 7;
			// 
			// btnAgregar
			// 
			this.btnAgregar.BackColor = System.Drawing.Color.Silver;
			this.btnAgregar.Location = new System.Drawing.Point(521, 19);
			this.btnAgregar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(108, 57);
			this.btnAgregar.TabIndex = 8;
			this.btnAgregar.Text = "Crear";
			this.btnAgregar.UseVisualStyleBackColor = false;
			this.btnAgregar.Click += new System.EventHandler(this.BtnAgregarClick);
			// 
			// btnModificar
			// 
			this.btnModificar.BackColor = System.Drawing.Color.Silver;
			this.btnModificar.Location = new System.Drawing.Point(381, 79);
			this.btnModificar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnModificar.Name = "btnModificar";
			this.btnModificar.Size = new System.Drawing.Size(109, 59);
			this.btnModificar.TabIndex = 9;
			this.btnModificar.Text = "Modificar";
			this.btnModificar.UseVisualStyleBackColor = false;
			this.btnModificar.Click += new System.EventHandler(this.BtnModificarClick);
			// 
			// btnEliminar
			// 
			this.btnEliminar.BackColor = System.Drawing.Color.Silver;
			this.btnEliminar.Location = new System.Drawing.Point(658, 50);
			this.btnEliminar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(115, 58);
			this.btnEliminar.TabIndex = 10;
			this.btnEliminar.Text = "Eiminar";
			this.btnEliminar.UseVisualStyleBackColor = false;
			this.btnEliminar.Click += new System.EventHandler(this.BtnEliminarClick);
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.BackColor = System.Drawing.Color.Silver;
			this.btnLimpiar.Location = new System.Drawing.Point(521, 79);
			this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.Size = new System.Drawing.Size(108, 59);
			this.btnLimpiar.TabIndex = 11;
			this.btnLimpiar.Text = "Limpiar";
			this.btnLimpiar.UseVisualStyleBackColor = false;
			this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiarClick);
			// 
			// dgvAlumnos
			// 
			this.dgvAlumnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvAlumnos.Location = new System.Drawing.Point(16, 173);
			this.dgvAlumnos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.dgvAlumnos.Name = "dgvAlumnos";
			this.dgvAlumnos.Size = new System.Drawing.Size(757, 231);
			this.dgvAlumnos.TabIndex = 12;
			// 
			// lblContraseña
			// 
			this.lblContraseña.Location = new System.Drawing.Point(16, 124);
			this.lblContraseña.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblContraseña.Name = "lblContraseña";
			this.lblContraseña.Size = new System.Drawing.Size(133, 28);
			this.lblContraseña.TabIndex = 13;
			this.lblContraseña.Text = "Contraseña:";
			// 
			// txtContraseña
			// 
			this.txtContraseña.BackColor = System.Drawing.Color.Silver;
			this.txtContraseña.Location = new System.Drawing.Point(157, 124);
			this.txtContraseña.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtContraseña.Multiline = true;
			this.txtContraseña.Name = "txtContraseña";
			this.txtContraseña.Size = new System.Drawing.Size(188, 27);
			this.txtContraseña.TabIndex = 14;
			// 
			// btnBuscar
			// 
			this.btnBuscar.BackColor = System.Drawing.Color.Silver;
			this.btnBuscar.Location = new System.Drawing.Point(381, 19);
			this.btnBuscar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.Size = new System.Drawing.Size(109, 57);
			this.btnBuscar.TabIndex = 15;
			this.btnBuscar.Text = "Buscar";
			this.btnBuscar.UseVisualStyleBackColor = false;
			this.btnBuscar.Click += new System.EventHandler(this.BtnBuscarClick);
			// 
			// Gestion
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Silver;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(792, 423);
			this.Controls.Add(this.btnBuscar);
			this.Controls.Add(this.txtContraseña);
			this.Controls.Add(this.lblContraseña);
			this.Controls.Add(this.dgvAlumnos);
			this.Controls.Add(this.btnLimpiar);
			this.Controls.Add(this.btnEliminar);
			this.Controls.Add(this.btnModificar);
			this.Controls.Add(this.btnAgregar);
			this.Controls.Add(this.txtEspecialidad);
			this.Controls.Add(this.txtApellidos);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.txtID);
			this.Controls.Add(this.blEspecialidad);
			this.Controls.Add(this.lblApellidos);
			this.Controls.Add(this.lblNombre);
			this.Controls.Add(this.lblID);
			this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.Name = "Gestion";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Gestion";
			((System.ComponentModel.ISupportInitialize)(this.dgvAlumnos)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Button btnBuscar;
		private System.Windows.Forms.TextBox txtContraseña;
		private System.Windows.Forms.Label lblContraseña;
		private System.Windows.Forms.DataGridView dgvAlumnos;
		private System.Windows.Forms.Button btnLimpiar;
		private System.Windows.Forms.Button btnEliminar;
		private System.Windows.Forms.Button btnModificar;
		private System.Windows.Forms.Button btnAgregar;
		private System.Windows.Forms.TextBox txtEspecialidad;
		private System.Windows.Forms.TextBox txtApellidos;
		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.TextBox txtID;
		private System.Windows.Forms.Label blEspecialidad;
		private System.Windows.Forms.Label lblApellidos;
		private System.Windows.Forms.Label lblNombre;
		private System.Windows.Forms.Label lblID;
	}
}
