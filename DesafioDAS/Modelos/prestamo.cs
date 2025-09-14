using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioDAS.Modelos
{
    public class Prestamo
    {
        public int IdentificadorLibro { get; set; }
        public int IdentificadorUsuario { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }
    }
}
