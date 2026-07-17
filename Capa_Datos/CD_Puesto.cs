using Capa_Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;
using System.Security.Policy;
using Microsoft.Win32;

namespace Capa_Datos
{
    public class CD_Puesto
    {
       public List<Puesto> Listar()
        {
            List<Puesto> lista = new List<Puesto>();
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select idPuesto, puesto from puesto");

                    SqlCommand cmd = new SqlCommand(query.ToString(), conexion);
                    cmd.CommandType = CommandType.Text;

                    conexion.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Puesto
                            {
                                idPuesto = Convert.ToInt32(reader["idPuesto"]),
                                puesto = reader["puesto"].ToString()
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    lista = new List<Puesto>();
                }
            }
            return lista;
        }
    }
}
