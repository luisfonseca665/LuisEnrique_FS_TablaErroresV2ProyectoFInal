using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TablaErroresV2
{
    public class Errores
    {
        public int Linea { get; set; }
        public string Error { get; set; }
        public string Tipo { get; set; }
        public string Justificacion { get; set; }
    }
}
