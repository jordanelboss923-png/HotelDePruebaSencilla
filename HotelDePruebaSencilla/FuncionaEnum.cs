using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelDePruebaSencilla
{
    public class FuncionaEnum
    {
        public enum TipoDocumento { Cedula, Pasaporte }

        public class Huesped         {
            public string Nombre { get; set; }
            public string Documento { get; set; }
            public TipoDocumento doc { get; set; }
        }

    }
}
