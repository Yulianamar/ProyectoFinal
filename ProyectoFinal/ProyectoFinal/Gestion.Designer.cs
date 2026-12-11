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
			this.lblID.Location = new System.Drawing.Point(12, 9);
			this.lblID.Name = "lblID";
			this.lblID.Size = new System.Drawing.Size(100, 23);
			this.lblID.TabIndex = 0;
			this.lblID.Text = "ID:";
			// 
			// lblNombre
			// 
			this.lblNombre.Location = new System.Drawing.Point(12, 39);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(100, 23);
			this.lblNombre.TabIndex = 1;
			this.lblNombre.Text = "Nombre:";
			// 
			// lblApellidos
			// 
			this.lblApellidos.Location = new System.Drawing.Point(12, 68);
			this.lblApellidos.Name = "lblApellidos";
			this.lblApellidos.Size = new System.Drawing.Size(100, 23);
			this.lblApellidos.TabIndex = 2;
			this.lblApellidos.Text = "Apellidos:";
			// 
			// blEspecialidad
			// 
			this.blEspecialidad.Location = new System.Drawing.Point(12, 101);
			this.blEspecialidad.Name = "blEspecialidad";
			this.blEspecialidad.Size = new System.Drawing.Size(100, 23);
			this.blEspecialidad.TabIndex = 3;
			this.blEspecialidad.Text = "Especialidad:";
			// 
			// txtID
			// 
			this.txtID.Location = new System.Drawing.Point(187, 9);
			this.txtID.Name = "txtID";
			this.txtID.Size = new System.Drawing.Size(100, 20);
			this.txtID.TabIndex = 4;
			// 
			// txtNombre
			// 
			this.txtNombre.Location = new System.Drawing.Point(187, 42);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(100, 20);
			this.txtNombre.TabIndex = 5;
			// 
			// txtApellidos
			// 
			this.txtApellidos.Location = new System.Drawing.Point(187, 80);
			this.txtApellidos.Name = "txtApellidos";
			this.txtApellidos.Size = new System.Drawing.Size(100, 20);
			this.txtApellidos.TabIndex = 6;
			// 
			// txtEspecialidad
			// 
			this.txtEspecialidad.Location = new System.Drawing.Point(187, 106);
			this.txtEspecialidad.Name = "txtEspecialidad";
			this.txtEspecialidad.Size = new System.Drawing.Size(100, 20);
			this.txtEspecialidad.TabIndex = 7;
			// 
			// btnAgregar
			// 
			this.btnAgregar.Location = new System.Drawing.Point(406, 37);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(75, 23);
			this.btnAgregar.TabIndex = 8;
			this.btnAgregar.Text = "Crear";
			this.btnAgregar.UseVisualStyleBackColor = true;
			this.btnAgregar.Click += new System.EventHandler(this.BtnAgregarClick);
			// 
			// btnModificar
			// 
			this.btnModificar.Location = new System.Drawing.Point(522, 39);
			this.btnModificar.Name = "btnModificar";
			this.btnModificar.Size = new System.Drawing.Size(75, 23);
			this.btnModificar.TabIndex = 9;
			this.btnModificar.Text = "Modificar";
			this.btnModificar.UseVisualStyleBackColor = true;
			this.btnModificar.Click += new System.EventHandler(this.BtnModificarClick);
			// 
			// btnEliminar
			// 
			this.btnEliminar.Location = new System.Drawing.Point(406, 112);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(75, 23);
			this.btnEliminar.TabIndex = 10;
			this.btnEliminar.Text = "Eiminar";
			this.btnEliminar.UseVisualStyleBackColor = true;
			this.btnEliminar.Click += new System.EventHandler(this.BtnEliminarClick);
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.Location = new System.Drawing.Point(509, 113);
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.Size = new System.Drawing.Size(75, 23);
			this.btnLimpiar.TabIndex = 11;
			this.btnLimpiar.Text = "Limpiar";
			this.btnLimpiar.UseVisualStyleBackColor = true;
			this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiarClick);
			// 
			// dgvAlumnos
			// 
			this.dgvAlumnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvAlumnos.Location = new System.Drawing.Point(12, 178);
			this.dgvAlumnos.Name = "dgvAlumnos";
			this.dgvAlumnos.Size = new System.Drawing.Size(585, 150);
			this.dgvAlumnos.TabIndex = 12;
			// 
			// lblContraseña
			// 
			this.lblContraseña.Location = new System.Drawing.Point(12, 137);
			this.lblContraseña.Name = "lblContraseña";
			this.lblContraseña.Size = new System.Drawing.Size(100, 23);
			this.lblContraseña.TabIndex = 13;
			this.lblContraseña.Text = "Contraseña:";
			// 
			// txtContraseña
			// 
			this.txtContraseña.Location = new System.Drawing.Point(187, 137);
			this.txtContraseña.Name = "txtContraseña";
			this.txtContraseña.Size = new System.Drawing.Size(100, 20);
			this.txtContraseña.TabIndex = 14;
			// 
			// btnBuscar
			// 
			this.btnBuscar.Location = new System.Drawing.Point(325, 77);
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.Size = new System.Drawing.Size(75, 23);
			this.btnBuscar.TabIndex = 15;
			this.btnBuscar.Text = "Buscar";
			this.btnBuscar.UseVisualStyleBackColor = true;
			this.btnBuscar.Click += new System.EventHandler(this.BtnBuscarClick);
			// 
			// Gestion
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(625, 340);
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
