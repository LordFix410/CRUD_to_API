using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Capa_Entidad;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace Capa_Datos
{
    public class CD_Usuarios
    {
        //MOSTRA USUARIOS
        public List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select u.idusuario, u.nombre, u.apellido, u.genero, u.puesto, u.contra, p.idPuesto, p.puesto AS puestoLetras from usuario u");
                    query.AppendLine("inner join puesto p on p.idPuesto = u.puesto");
                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;
                    oConexion.Open();

                    using(SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Usuario()
                            {
                                idUsuario = Convert.ToInt32(reader["idusuario"]),
                                nombre = reader["nombre"].ToString().ToUpper(),
                                apellido = reader["apellido"].ToString().ToUpper(),
                                genero = Convert.ToBoolean(reader["genero"]),
                                puesto = new Puesto { idPuesto = Convert.ToInt32(reader["idPuesto"]), puesto = reader["puestoLetras"].ToString().ToUpper() },
                                contra = reader["contra"].ToString()
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    lista = new List<Usuario>();
                    Console.WriteLine(ex.Message);
                }
            }
            return lista;
        }

        //REGISTRAR USUARIOS

         public int Registrar(Usuario us, out string mensaje)
        {
            int idObtenido = 0;
            mensaje = string.Empty;

            using (SqlConnection con = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SP_REGISTRARUSUARIO", con);
                    cmd.Parameters.AddWithValue("Nombre", us.nombre);
                    cmd.Parameters.AddWithValue("Apellido", us.apellido);
                    cmd.Parameters.AddWithValue("Genero", us.genero);
                    cmd.Parameters.AddWithValue("Puesto", us.puesto.idPuesto);
                    cmd.Parameters.AddWithValue("Contra", us.contra);
                    cmd.Parameters.Add("IdGenerado", SqlDbType.Int).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output;

                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    idObtenido = Convert.ToInt32(cmd.Parameters["IdGenerado"].Value);
                    mensaje = cmd.Parameters["Mensaje"].Value.ToString();    
                }
                catch (Exception ex)
                {
                    mensaje = ex.Message;
                    idObtenido = 0;
                }
            }
            return idObtenido;
         }
        
        //EDITAR USUARIO

        public bool Editar(Usuario oUsu, out string mensaje)
        {
            mensaje = string.Empty;
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SP_EDITARUSUARIO", con);
                    cmd.Parameters.AddWithValue("Id", oUsu.idUsuario);
                    cmd.Parameters.AddWithValue("Nombre", oUsu.nombre);
                    cmd.Parameters.AddWithValue("Apellido", oUsu.apellido);
                    cmd.Parameters.AddWithValue("Genero", oUsu.genero);
                    cmd.Parameters.AddWithValue("Puesto", oUsu.puesto.idPuesto);
                    cmd.Parameters.AddWithValue("Contra", oUsu.contra);
                    cmd.Parameters.Add("Respuesta", SqlDbType.Int).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output;

                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    respuesta = Convert.ToBoolean(cmd.Parameters["Respuesta"].Value);
                    mensaje = cmd.Parameters["Mensaje"].Value.ToString();
                }
                catch (Exception ex)
                {
                    respuesta = false;
                    mensaje = ex.Message;
                    Console.WriteLine(mensaje);
                }
            }
            return respuesta;
        }

        //LIMINAR USUARIO
        public bool Eliminar(int id, out string mensaje)
        {
            mensaje = string.Empty;
            bool respuesta = false;

            using (SqlConnection con = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SP_ELIMINARUSUARIO", con);
                    cmd.Parameters.AddWithValue("Id", id);
                    cmd.Parameters.Add("Respuesta", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output;

                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    respuesta = Convert.ToBoolean(cmd.Parameters["Respuesta"].Value);
                    mensaje = cmd.Parameters["Mensaje"].Value.ToString();
                }
                catch (Exception ex)
                {
                    mensaje += ex.Message;
                    respuesta = false;
                }
            }
            return respuesta;
        }
        
    }
}
