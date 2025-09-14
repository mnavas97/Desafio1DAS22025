using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

using System.Windows.Forms;



namespace DesafioDAS.Modelos

{
    public class FuncionesBiblioteca
    {
        public List<Libro> Libros;
        public List<Usuario> Usuarios;
        public List<Prestamo> Prestamos;
        public FuncionesBiblioteca()
        {
            Libros = new List<Libro>();
            Usuarios = new List<Usuario>();
            Prestamos = new List<Prestamo>();
        }

        public void AgregarLibro(int IdentificadorLibro, string titulo, string autor, int Anio)
        {
            Libro LibroNuevo = new Libro();
            LibroNuevo.IdentificadorLibro = IdentificadorLibro;
            LibroNuevo.Titulo = titulo;
            LibroNuevo.Autor = autor;
            LibroNuevo.Anio = Anio;
            Libros.Add(LibroNuevo);
        }

        public void AgregarUsuario(int IdentificadorUsuario, string Nombres, string Apellidos, string Telefono)
        {
            Usuario UsuarioNuevo = new Usuario();
            UsuarioNuevo.IdentificadorUsuario = IdentificadorUsuario;
            UsuarioNuevo.Nombres = Nombres;
            UsuarioNuevo.Apellidos = Apellidos;
            UsuarioNuevo.Telefono = Telefono;
            Usuarios.Add(UsuarioNuevo);
        }

        public void EliminarLibro(int IdentificadorLibro)

        {
            Libro LibroEliminar = Libros.FirstOrDefault(l => l.IdentificadorLibro == IdentificadorLibro);
            if (LibroEliminar != null)
            {
                Libros.Remove(LibroEliminar);
            }
        }

        public void EliminarUsuario(int IdentificadorUsuario)
        {
            Usuario UsuarioEliminar = Usuarios.FirstOrDefault(u => u.IdentificadorUsuario == IdentificadorUsuario);
            if (UsuarioEliminar != null)
            {
                Usuarios.Remove(UsuarioEliminar);
            }
        }
        public void EditarLibro(int IdentificadorLibro, string nuevoTitulo, string nuevoAutor, int nuevoAnio)
        {
            Libro LibroEditar = Libros.FirstOrDefault(l => l.IdentificadorLibro == IdentificadorLibro);
            if (LibroEditar != null)
            {
                LibroEditar.Titulo = nuevoTitulo;
                LibroEditar.Autor = nuevoAutor;
                LibroEditar.Anio = nuevoAnio;
            }
        }
        public void EditarUsuario(int IdentificadorUsuario, string nuevoNombres, string nuevoApellidos, string nuevoTelefono)
        {
            Usuario UsuarioEditar = Usuarios.FirstOrDefault(u => u.IdentificadorUsuario == IdentificadorUsuario);
            if (UsuarioEditar != null)
            {
                UsuarioEditar.Nombres = nuevoNombres;
                UsuarioEditar.Apellidos = nuevoApellidos;
                UsuarioEditar.Telefono = nuevoTelefono;
            }
        }
        public string PrestarLibro(int IdentificadorLibro, int IdentificadorUsuario)
        {
            Libro LibroPrestar = Libros.FirstOrDefault(l => l.IdentificadorLibro == IdentificadorLibro);
            Usuario UsuarioPrestar = Usuarios.FirstOrDefault(u => u.IdentificadorUsuario == IdentificadorUsuario);
            if (LibroPrestar != null && UsuarioPrestar != null)
            {
                if (!LibroPrestar.Prestado)
                {
                    Prestamo NuevoPrestamo = new Prestamo
                    {
                        IdentificadorLibro = IdentificadorLibro,
                        IdentificadorUsuario = IdentificadorUsuario,
                        FechaPrestamo = DateTime.Now,
                        FechaDevolucion = DateTime.MinValue,
                    };
                    Prestamos.Add(NuevoPrestamo);
                    LibroPrestar.Prestado = true;
                    return "Libro prestado";
                }
                else
                {
                    return "El libro ya estaba prestado";
                }
            }
            else
            {
                return "El libro o usuario no ha sido encontrado";
            }
        }
        public string DevolverLibro(int IdentificadorLibro)

        {
            Prestamo DevolucionPrestamo = Prestamos.FirstOrDefault(p => p.IdentificadorLibro == IdentificadorLibro && p.FechaDevolucion == DateTime.MinValue);

            if (DevolucionPrestamo != null)
            {
                Libro LibroRegresado = Libros.FirstOrDefault(l => l.IdentificadorLibro == IdentificadorLibro);
                if (LibroRegresado != null)
                {
                    DevolucionPrestamo.FechaDevolucion = DateTime.Now;
                    LibroRegresado.Prestado = false;
                    return "El libro ha sido retornado";
                }
                else
                {
                    return "El libro no ha sido encontrado";
                }
            }
            else
            {
                return "El prestamo no ha sido encontrado, por favor revisa nuevamente";
            }
        }
    }
}

