using Capa_Entidad;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class Usuario
    {
        public int idUsuario {  get; set; }
        public string nombre { get; set; }
        public string apellido {  get; set; }
        public bool genero { get; set; }
        public Puesto puesto { get; set; }
        public string contra { get; set; }
    }
}
