using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using CapaDatos;

namespace CapaDatos
{
    public class CD_Puesto
    {
        public List<Puesto> Listar()
        {
            List<Puesto> lista = new List<Puesto>();
            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select idPuesto, puesto from puesto");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while(dr.Read())
                        {
                            lista.Add(new Puesto()
                            {
                                idPuesto = Convert.ToInt32(dr["idPuesto"]),
                                puesto = dr["puesto"].ToString()
                            });
                        }    
                    }    
                }
                catch (Exception ex)
                {
                    lista = new List<Puesto>();
                }
            }
            return lista;
        }            
    }
}
