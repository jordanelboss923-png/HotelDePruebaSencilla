using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using static HotelDePruebaSencilla.Tipos;

namespace HotelDePruebaSencilla
{
    public class Habitacion
    {
        private decimal _tarifaBase;
        public int Numero { get; set; }
        public EstadoHabitacion Estado { get; set; }

        public decimal TarifaBase 
        {
            get { return _tarifaBase; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Tarifa negativa no permitida.");
                _tarifaBase = value;
            }
        
        }

        public int Capacidad 
        {
            get { return Capacidad; }
            set
            {
                if (value < 1 || value > 10)
                    throw new ArgumentException("Capacidad debe estar entre 1 y 10.");
                Capacidad = value;
            }
            

        }
    }
}
