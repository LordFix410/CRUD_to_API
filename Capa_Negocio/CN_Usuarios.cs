using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

using Capa_Datos;

namespace Capa_Negocio
{
    public class CN_Usuarios
    {
        CD_Usuarios usuarios = new CD_Usuarios();
        public List<Usuario> Lista()
        {
            return usuarios.Listar();
        }

        public int Registrar(Usuario usuarario, out string mensaje)
        {
            mensaje = string.Empty;

            if (usuarario.nombre == "") mensaje += "Es necesario un nombre\n";
            if (usuarario.apellido == "") mensaje += "Es necesario un apellido\n";
            if (usuarario.contra == "") mensaje += "Es necesario una contraseña\n";

            if (mensaje != string.Empty) return 0;
            return usuarios.Registrar(usuarario, out mensaje);
        }

        public bool Editar(Usuario usuarario, out string mensaje)
        {
            mensaje = string.Empty;
            if (usuarario.nombre == "") mensaje += "Es necesario un nombre\n";
            if (usuarario.apellido == "") mensaje += "Es necesario un apellido\n";
            if (usuarario.contra == "") mensaje += "Es necesario una contraseña\n";

            if(mensaje!=string.Empty) return false;
            return usuarios.Editar(usuarario, out mensaje);
        }

        public bool Eliminar(int id, out string mensaje)
        {
            mensaje = string.Empty;

            if (id < 0) mensaje += "ID FUERA DE RANGO";
            if(mensaje!=string.Empty) return false;

            return usuarios.Eliminar(id, out mensaje);
        }
    }
}
