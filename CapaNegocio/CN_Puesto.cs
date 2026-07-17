using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;

namespace CapaNegocio
{
    public class CN_Puesto
    {
        private CD_Puesto obj_puesto = new CD_Puesto();

        public List<Puesto> Listar()
        {
            return obj_puesto.Listar();
        }
    }
}
