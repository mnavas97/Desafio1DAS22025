
namespace DesafioDAS
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Libros = new System.Windows.Forms.TabPage();
            this.btnEditarlibro = new System.Windows.Forms.Button();
            this.btnEliminarlibro = new System.Windows.Forms.Button();
            this.btnAgregarLibro = new System.Windows.Forms.Button();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.txtAño = new System.Windows.Forms.TextBox();
            this.txtIdentificador = new System.Windows.Forms.TextBox();
            this.dgvLibros = new System.Windows.Forms.DataGridView();
            this.Usuarios = new System.Windows.Forms.TabPage();
            this.btnEditarUsuario = new System.Windows.Forms.Button();
            this.btnEliminarUsuario = new System.Windows.Forms.Button();
            this.btnAgregarUsuario = new System.Windows.Forms.Button();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.txtNumerotel = new System.Windows.Forms.TextBox();
            this.txtIdentificadorUsuario = new System.Windows.Forms.TextBox();
            this.txtNombres = new System.Windows.Forms.TextBox();
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvPrestamoActivo = new System.Windows.Forms.DataGridView();
            this.dgvPrestamoUsuario = new System.Windows.Forms.DataGridView();
            this.dgvPrestamoLibros = new System.Windows.Forms.DataGridView();
            this.btnDevolverlibro = new System.Windows.Forms.Button();
            this.btnPrestarlibro = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.Libros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).BeginInit();
            this.Usuarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamoActivo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamoUsuario)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamoLibros)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.Libros);
            this.tabControl1.Controls.Add(this.Usuarios);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(42, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(938, 572);
            this.tabControl1.TabIndex = 0;
            // 
            // Libros
            // 
            this.Libros.Controls.Add(this.btnEditarlibro);
            this.Libros.Controls.Add(this.btnEliminarlibro);
            this.Libros.Controls.Add(this.btnAgregarLibro);
            this.Libros.Controls.Add(this.txtTitulo);
            this.Libros.Controls.Add(this.txtAutor);
            this.Libros.Controls.Add(this.txtAño);
            this.Libros.Controls.Add(this.txtIdentificador);
            this.Libros.Controls.Add(this.dgvLibros);
            this.Libros.Location = new System.Drawing.Point(4, 22);
            this.Libros.Name = "Libros";
            this.Libros.Padding = new System.Windows.Forms.Padding(3);
            this.Libros.Size = new System.Drawing.Size(930, 546);
            this.Libros.TabIndex = 0;
            this.Libros.Text = "Libros";
            this.Libros.UseVisualStyleBackColor = true;
            // 
            // btnEditarlibro
            // 
            this.btnEditarlibro.Location = new System.Drawing.Point(455, 90);
            this.btnEditarlibro.Name = "btnEditarlibro";
            this.btnEditarlibro.Size = new System.Drawing.Size(134, 24);
            this.btnEditarlibro.TabIndex = 7;
            this.btnEditarlibro.Text = "Editar";
            this.btnEditarlibro.UseVisualStyleBackColor = true;
            this.btnEditarlibro.Click += new System.EventHandler(this.btnEditarlibro_Click_1);
            // 
            // btnEliminarlibro
            // 
            this.btnEliminarlibro.Location = new System.Drawing.Point(549, 47);
            this.btnEliminarlibro.Name = "btnEliminarlibro";
            this.btnEliminarlibro.Size = new System.Drawing.Size(134, 24);
            this.btnEliminarlibro.TabIndex = 6;
            this.btnEliminarlibro.Text = "Eliminar";
            this.btnEliminarlibro.UseVisualStyleBackColor = true;
            this.btnEliminarlibro.Click += new System.EventHandler(this.btnEliminarlibro_Click_1);
            // 
            // btnAgregarLibro
            // 
            this.btnAgregarLibro.Location = new System.Drawing.Point(348, 47);
            this.btnAgregarLibro.Name = "btnAgregarLibro";
            this.btnAgregarLibro.Size = new System.Drawing.Size(134, 24);
            this.btnAgregarLibro.TabIndex = 5;
            this.btnAgregarLibro.Text = "Agregar";
            this.btnAgregarLibro.UseVisualStyleBackColor = true;
            this.btnAgregarLibro.Click += new System.EventHandler(this.btnAgregarLibro_Click_1);
            // 
            // txtTitulo
            // 
            this.txtTitulo.Location = new System.Drawing.Point(33, 90);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(151, 20);
            this.txtTitulo.TabIndex = 4;
            this.txtTitulo.Text = "Titulo";
            // 
            // txtAutor
            // 
            this.txtAutor.Location = new System.Drawing.Point(33, 131);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.Size = new System.Drawing.Size(151, 20);
            this.txtAutor.TabIndex = 3;
            this.txtAutor.Text = "Autor";
            // 
            // txtAño
            // 
            this.txtAño.Location = new System.Drawing.Point(33, 166);
            this.txtAño.Name = "txtAño";
            this.txtAño.Size = new System.Drawing.Size(151, 20);
            this.txtAño.TabIndex = 2;
            this.txtAño.Text = "Anio";
            // 
            // txtIdentificador
            // 
            this.txtIdentificador.Location = new System.Drawing.Point(33, 47);
            this.txtIdentificador.Name = "txtIdentificador";
            this.txtIdentificador.Size = new System.Drawing.Size(151, 20);
            this.txtIdentificador.TabIndex = 1;
            this.txtIdentificador.Text = "Identificador";
            // 
            // dgvLibros
            // 
            this.dgvLibros.AllowUserToAddRows = false;
            this.dgvLibros.AllowUserToDeleteRows = false;
            this.dgvLibros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLibros.Location = new System.Drawing.Point(33, 205);
            this.dgvLibros.Name = "dgvLibros";
            this.dgvLibros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLibros.Size = new System.Drawing.Size(650, 280);
            this.dgvLibros.TabIndex = 0;
            this.dgvLibros.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLibros_CellContentClick);
            // 
            // Usuarios
            // 
            this.Usuarios.Controls.Add(this.btnEditarUsuario);
            this.Usuarios.Controls.Add(this.btnEliminarUsuario);
            this.Usuarios.Controls.Add(this.btnAgregarUsuario);
            this.Usuarios.Controls.Add(this.txtApellidos);
            this.Usuarios.Controls.Add(this.txtNumerotel);
            this.Usuarios.Controls.Add(this.txtIdentificadorUsuario);
            this.Usuarios.Controls.Add(this.txtNombres);
            this.Usuarios.Controls.Add(this.dgvUsuarios);
            this.Usuarios.Location = new System.Drawing.Point(4, 22);
            this.Usuarios.Name = "Usuarios";
            this.Usuarios.Padding = new System.Windows.Forms.Padding(3);
            this.Usuarios.Size = new System.Drawing.Size(930, 546);
            this.Usuarios.TabIndex = 1;
            this.Usuarios.Text = "Usuarios";
            this.Usuarios.UseVisualStyleBackColor = true;
            // 
            // btnEditarUsuario
            // 
            this.btnEditarUsuario.Location = new System.Drawing.Point(562, 97);
            this.btnEditarUsuario.Name = "btnEditarUsuario";
            this.btnEditarUsuario.Size = new System.Drawing.Size(134, 24);
            this.btnEditarUsuario.TabIndex = 15;
            this.btnEditarUsuario.Text = "Editar";
            this.btnEditarUsuario.UseVisualStyleBackColor = true;
            this.btnEditarUsuario.Click += new System.EventHandler(this.btnEditarUsuario_Click_1);
            // 
            // btnEliminarUsuario
            // 
            this.btnEliminarUsuario.Location = new System.Drawing.Point(656, 54);
            this.btnEliminarUsuario.Name = "btnEliminarUsuario";
            this.btnEliminarUsuario.Size = new System.Drawing.Size(134, 24);
            this.btnEliminarUsuario.TabIndex = 14;
            this.btnEliminarUsuario.Text = "Eliminar";
            this.btnEliminarUsuario.UseVisualStyleBackColor = true;
            this.btnEliminarUsuario.Click += new System.EventHandler(this.btnEliminarUsuario_Click_1);
            // 
            // btnAgregarUsuario
            // 
            this.btnAgregarUsuario.Location = new System.Drawing.Point(455, 54);
            this.btnAgregarUsuario.Name = "btnAgregarUsuario";
            this.btnAgregarUsuario.Size = new System.Drawing.Size(134, 24);
            this.btnAgregarUsuario.TabIndex = 13;
            this.btnAgregarUsuario.Text = "Agregar";
            this.btnAgregarUsuario.UseVisualStyleBackColor = true;
            this.btnAgregarUsuario.Click += new System.EventHandler(this.btnAgregarUsuario_Click_1);
            // 
            // txtApellidos
            // 
            this.txtApellidos.Location = new System.Drawing.Point(140, 110);
            this.txtApellidos.Name = "txtApellidos";
            this.txtApellidos.Size = new System.Drawing.Size(151, 20);
            this.txtApellidos.TabIndex = 12;
            this.txtApellidos.Text = "Apellidos";
            // 
            // txtNumerotel
            // 
            this.txtNumerotel.Location = new System.Drawing.Point(140, 150);
            this.txtNumerotel.Name = "txtNumerotel";
            this.txtNumerotel.Size = new System.Drawing.Size(151, 20);
            this.txtNumerotel.TabIndex = 11;
            this.txtNumerotel.Text = "Telefono";
            // 
            // txtIdentificadorUsuario
            // 
            this.txtIdentificadorUsuario.Location = new System.Drawing.Point(140, 35);
            this.txtIdentificadorUsuario.Name = "txtIdentificadorUsuario";
            this.txtIdentificadorUsuario.Size = new System.Drawing.Size(151, 20);
            this.txtIdentificadorUsuario.TabIndex = 10;
            this.txtIdentificadorUsuario.Text = "ID usuario";
            // 
            // txtNombres
            // 
            this.txtNombres.Location = new System.Drawing.Point(140, 74);
            this.txtNombres.Name = "txtNombres";
            this.txtNombres.Size = new System.Drawing.Size(151, 20);
            this.txtNombres.TabIndex = 9;
            this.txtNombres.Text = "Nombres";
            // 
            // dgvUsuarios
            // 
            this.dgvUsuarios.AllowUserToAddRows = false;
            this.dgvUsuarios.AllowUserToDeleteRows = false;
            this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsuarios.Location = new System.Drawing.Point(140, 212);
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsuarios.Size = new System.Drawing.Size(650, 280);
            this.dgvUsuarios.TabIndex = 8;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dgvPrestamoActivo);
            this.tabPage3.Controls.Add(this.dgvPrestamoUsuario);
            this.tabPage3.Controls.Add(this.dgvPrestamoLibros);
            this.tabPage3.Controls.Add(this.btnDevolverlibro);
            this.tabPage3.Controls.Add(this.btnPrestarlibro);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(930, 546);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Prestamos";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvPrestamoActivo
            // 
            this.dgvPrestamoActivo.AllowUserToAddRows = false;
            this.dgvPrestamoActivo.AllowUserToDeleteRows = false;
            this.dgvPrestamoActivo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrestamoActivo.Location = new System.Drawing.Point(646, 197);
            this.dgvPrestamoActivo.Name = "dgvPrestamoActivo";
            this.dgvPrestamoActivo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestamoActivo.Size = new System.Drawing.Size(257, 269);
            this.dgvPrestamoActivo.TabIndex = 19;
            // 
            // dgvPrestamoUsuario
            // 
            this.dgvPrestamoUsuario.AllowUserToAddRows = false;
            this.dgvPrestamoUsuario.AllowUserToDeleteRows = false;
            this.dgvPrestamoUsuario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrestamoUsuario.Location = new System.Drawing.Point(341, 197);
            this.dgvPrestamoUsuario.Name = "dgvPrestamoUsuario";
            this.dgvPrestamoUsuario.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestamoUsuario.Size = new System.Drawing.Size(257, 269);
            this.dgvPrestamoUsuario.TabIndex = 18;
            // 
            // dgvPrestamoLibros
            // 
            this.dgvPrestamoLibros.AllowUserToAddRows = false;
            this.dgvPrestamoLibros.AllowUserToDeleteRows = false;
            this.dgvPrestamoLibros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrestamoLibros.Location = new System.Drawing.Point(29, 197);
            this.dgvPrestamoLibros.Name = "dgvPrestamoLibros";
            this.dgvPrestamoLibros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestamoLibros.Size = new System.Drawing.Size(257, 269);
            this.dgvPrestamoLibros.TabIndex = 17;
            // 
            // btnDevolverlibro
            // 
            this.btnDevolverlibro.Location = new System.Drawing.Point(464, 94);
            this.btnDevolverlibro.Name = "btnDevolverlibro";
            this.btnDevolverlibro.Size = new System.Drawing.Size(134, 24);
            this.btnDevolverlibro.TabIndex = 16;
            this.btnDevolverlibro.Text = "Devolver";
            this.btnDevolverlibro.UseVisualStyleBackColor = true;
            this.btnDevolverlibro.Click += new System.EventHandler(this.btnDevolverlibro_Click_1);
            // 
            // btnPrestarlibro
            // 
            this.btnPrestarlibro.Location = new System.Drawing.Point(263, 94);
            this.btnPrestarlibro.Name = "btnPrestarlibro";
            this.btnPrestarlibro.Size = new System.Drawing.Size(134, 24);
            this.btnPrestarlibro.TabIndex = 15;
            this.btnPrestarlibro.Text = "Prestar";
            this.btnPrestarlibro.UseVisualStyleBackColor = true;
            this.btnPrestarlibro.Click += new System.EventHandler(this.btnPrestarlibro_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1096, 607);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.Libros.ResumeLayout(false);
            this.Libros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).EndInit();
            this.Usuarios.ResumeLayout(false);
            this.Usuarios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamoActivo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamoUsuario)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamoLibros)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage Libros;
        private System.Windows.Forms.DataGridView dgvLibros;
        private System.Windows.Forms.TabPage Usuarios;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnEditarlibro;
        private System.Windows.Forms.Button btnEliminarlibro;
        private System.Windows.Forms.Button btnAgregarLibro;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.TextBox txtAño;
        private System.Windows.Forms.TextBox txtIdentificador;
        private System.Windows.Forms.Button btnEditarUsuario;
        private System.Windows.Forms.Button btnEliminarUsuario;
        private System.Windows.Forms.Button btnAgregarUsuario;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.TextBox txtNumerotel;
        private System.Windows.Forms.TextBox txtIdentificadorUsuario;
        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.DataGridView dgvUsuarios;
        private System.Windows.Forms.Button btnDevolverlibro;
        private System.Windows.Forms.Button btnPrestarlibro;
        private System.Windows.Forms.DataGridView dgvPrestamoActivo;
        private System.Windows.Forms.DataGridView dgvPrestamoUsuario;
        private System.Windows.Forms.DataGridView dgvPrestamoLibros;
    }
}

