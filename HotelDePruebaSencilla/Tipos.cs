using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelDePruebaSencilla
{
    public class Tipos
    {
        public enum EstadoHabitacion { Disponible, Ocupada, Reservada, Matenimiento }

        public struct Dinero 
        {
            public readonly decimal Monto;
            public Dinero(decimal monto) { Monto = monto; }
            public decimal ConItbis()
            {
                return Monto * 1.18m;
            }
        }
    }
}
