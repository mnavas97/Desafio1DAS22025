using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DesafioDAS.Modelos;
using System.Windows.Forms;

namespace DesafioDAS
{
    public partial class Form1 : Form
    {
        private FuncionesBiblioteca controlador = new FuncionesBiblioteca();
        public Form1()
        {
            InitializeComponent();
            DatosIniciales();
            ActualizarTodo();
        }

        private void DatosIniciales()
        {
            controlador.AgregarLibro(1, "Amanecer en la cosecha", "Suzanne Collins", 2025);
            controlador.AgregarUsuario(1, "Marcelo", "Navas", "70102250");
        }


        private void Form1_Load(object sender, EventArgs e)
        {
        }


        private void ActualizarTodo()
        {
            ActualizarDgvLibros();
            ActualizarDgvUsuarios();
            ActualizardgvPrestamo();

        }

        private void ActualizarDgvLibros()
        {
            dgvLibros.DataSource = null; 
            dgvLibros.DataSource = controlador.Libros;
        }

        private void ActualizarDgvUsuarios()
        {
            dgvUsuarios.DataSource = null; 
            dgvUsuarios.DataSource = controlador.Usuarios;
        }

        private void ActualizardgvPrestamo()
        {
            dgvPrestamoLibros.DataSource = null;
            dgvPrestamoLibros.DataSource = controlador.Libros;

            dgvPrestamoUsuario.DataSource = null;
            dgvPrestamoUsuario.DataSource = controlador.Usuarios;

            dgvPrestamoActivo.DataSource = null;
            dgvPrestamoActivo.DataSource = controlador.Prestamos;
        }


        private void btnAgregarLibro_Click_1(object sender, EventArgs e)
        {
            try
            {
                int IdentificadorLibro = int.Parse(txtIdentificador.Text);
                string titulo = txtTitulo.Text;
                string autor = txtAutor.Text;
                int anio = int.Parse(txtAño.Text);
                controlador.AgregarLibro(IdentificadorLibro, titulo, autor, anio);
                txtIdentificador.Clear();
                txtTitulo.Clear();
                txtAutor.Clear();
                txtAño.Clear();
                MessageBox.Show("Libro Agregado");
                ActualizarTodo();
            }
            catch (FormatException)
            {
                MessageBox.Show("El ID y anio solo pueden contener numeros");
            }
        }

        private void btnEliminarlibro_Click_1(object sender, EventArgs e)
        {
            if (dgvLibros.SelectedRows.Count > 0)
            {
                var filaSeleccionada = dgvLibros.SelectedRows[0];
                if (filaSeleccionada.Cells["IdentificadorLibro"].Value != null && int.TryParse(filaSeleccionada.Cells["IdentificadorLibro"].Value.ToString(), out int IdentificadorLibro))
                {
                    controlador.EliminarLibro(IdentificadorLibro);
                    MessageBox.Show("Libro eliminado");
                    ActualizarTodo();
                }
                else
                {
                    MessageBox.Show("El ID del libro no es válido");
                }
            }
            else
            {
                MessageBox.Show("Por favor selecciona una fila.");
            }
        }

        private void btnEditarlibro_Click_1(object sender, EventArgs e)
        {
            if (dgvLibros.SelectedRows.Count > 0)
            {
                try
                {
                    var filaSeleccionada = dgvLibros.SelectedRows[0];
                    if (filaSeleccionada.Cells["IdentificadorLibro"].Value != null && int.TryParse(filaSeleccionada.Cells["IdentificadorLibro"].Value.ToString(), out int IdentificadorLibro))
                    {
                        string nuevoTitulo = txtTitulo.Text;
                        string nuevoAutor = txtAutor.Text;
                        int nuevoAnio = int.Parse(txtAño.Text);
                        controlador.EditarLibro(IdentificadorLibro, nuevoTitulo, nuevoAutor, nuevoAnio);
                        MessageBox.Show("Libro ha sido editado");
                        ActualizarTodo();
                        txtIdentificador.Clear();
                        txtTitulo.Clear();
                        txtAutor.Clear();
                        txtAño.Clear();
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("El ID y año solo pueden contener números");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un libro para editar");
            }
        }

        private void btnAgregarUsuario_Click_1(object sender, EventArgs e)
        {
            try
            {
                int IdentificadorUsuario = int.Parse(txtIdentificadorUsuario.Text);
                string nombres = txtNombres.Text;
                string apellidos = txtApellidos.Text;
                string telefono = txtNumerotel.Text;
                controlador.AgregarUsuario(IdentificadorUsuario, nombres, apellidos, telefono);
                txtIdentificadorUsuario.Clear();
                txtNombres.Clear();
                txtApellidos.Clear();
                txtNumerotel.Clear();
                MessageBox.Show("Usuario Agregado");
                ActualizarTodo();
            }
            catch (FormatException)
            {
                MessageBox.Show("El ID del usuario solo puede contener numeros");
            }
        }

        private void btnEliminarUsuario_Click_1(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                var filaSeleccionada = dgvUsuarios.SelectedRows[0];
                if (filaSeleccionada.Cells["IdentificadorUsuario"].Value != null && int.TryParse(filaSeleccionada.Cells["IdentificadorUsuario"].Value.ToString(), out int IdentificadorUsuario))
                {
                    controlador.EliminarUsuario(IdentificadorUsuario);
                    MessageBox.Show("Usuario Eliminado");
                    ActualizarTodo();
                }
                else
                {
                    MessageBox.Show("El ID del usuario no es válido");
                }
            }
            else
            {
                MessageBox.Show("Por favor selecciona una fila.");
            }
        }

        private void btnEditarUsuario_Click_1(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                try
                {
                    var filaSeleccionada = dgvUsuarios.SelectedRows[0];
                    if (filaSeleccionada.Cells["IdentificadorUsuario"].Value != null && int.TryParse(filaSeleccionada.Cells["IdentificadorUsuario"].Value.ToString(), out int IdentificadorUsuario))
                    {
                        string nuevoNombres = txtNombres.Text;
                        string nuevoApellidos = txtApellidos.Text;
                        string nuevoTelefono = txtNumerotel.Text;
                        controlador.EditarUsuario(IdentificadorUsuario, nuevoNombres, nuevoApellidos, nuevoTelefono);
                        MessageBox.Show("Usuario ha sido editado");
                        txtIdentificadorUsuario.Clear();
                        txtNombres.Clear();
                        txtApellidos.Clear();
                        txtNumerotel.Clear();
                        ActualizarTodo();
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("El ID y telefono solo pueden contener numeros");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un usuario para editar");
            }
        }

        private void btnPrestarlibro_Click_1(object sender, EventArgs e)
        {
            if (dgvPrestamoLibros.SelectedRows.Count > 0 && dgvPrestamoUsuario.SelectedRows.Count > 0)
            {
                try
                {
                    var libroSeleccionado = dgvPrestamoLibros.SelectedRows[0];
                    var usuarioSeleccionado = dgvPrestamoUsuario.SelectedRows[0];
                    if (libroSeleccionado.Cells["IdentificadorLibro"].Value != null && usuarioSeleccionado.Cells["IdentificadorUsuario"].Value != null && int.TryParse(libroSeleccionado.Cells["IdentificadorLibro"].Value.ToString(), out int IdentificadorLibro) && int.TryParse(usuarioSeleccionado.Cells["IdentificadorUsuario"].Value.ToString(), out int IdentificadorUsuario))
                    {
                        string return1 = controlador.PrestarLibro(IdentificadorLibro, IdentificadorUsuario);
                        MessageBox.Show(return1);
                        ActualizarTodo();
                    }
                    else
                    {
                        MessageBox.Show("Los ID del libro o usuario no son validos");
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Los ID no son correctos");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un libro y usuario para realizar el prestamo");
            }
        }

        private void btnDevolverlibro_Click_1(object sender, EventArgs e)
        {
            if (dgvPrestamoActivo.SelectedRows.Count > 0)
            {
                try
                {
                    var filaSeleccionada = dgvPrestamoActivo.SelectedRows[0];
                    if (filaSeleccionada.Cells["IdentificadorLibro"].Value != null && int.TryParse(filaSeleccionada.Cells["IdentificadorLibro"].Value.ToString(), out int IdentificadorLibro))
                    {
                        string return2 = controlador.DevolverLibro(IdentificadorLibro);
                        MessageBox.Show(return2);
                        ActualizarTodo();
                    }
                    else
                    {
                        MessageBox.Show("El ID del libro no es valido");
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("El ID del libro no es valido");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un libro prestado");
            }
        }

        private void dgvLibros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
