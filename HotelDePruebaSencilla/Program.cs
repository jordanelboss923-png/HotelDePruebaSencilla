using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HotelDePruebaSencilla.Tipos;

namespace HotelDePruebaSencilla
{
    internal class Program
    {
        static void Main(string[] args)
        {
            object caja = 1500m;
            decimal d = (decimal)caja;
            decimal t;
            if(decimal.TryParse("2500", out t))
                Console.WriteLine(new Dinero(t).ConItbis());

            dynamic x = 3000m;

            Console.WriteLine(x * 1.18m);

        }
    }
}
