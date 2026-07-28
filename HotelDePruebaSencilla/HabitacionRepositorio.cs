using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace HotelDePruebaSencilla
{
    public List<Habitacion> Listar()
    {
        var lista = new List<Habitacion>();
        string cs = @"Server=.\SQLEXPRESS;Database=porro;Integrated Security=true;";

        using (var cn = new SqlConnection(cs))
        {
            cn.Open();
            string sql = "SELECT Numero, TarifaBase FROM Habitaciones";
            using (var cmd = new SqlCommand(sql, cn))
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    lista.Add(new Habitacion
                    {
                        Numero = Convert.ToInt32(dr["Numero"]),
                        TarifaBase = Convert.ToDecimal(dr["TarifaBase"])
                    });
                }
            
            }
        }
        return lista;
    }
}
