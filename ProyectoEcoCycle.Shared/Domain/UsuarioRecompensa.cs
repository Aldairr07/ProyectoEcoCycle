using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class UsuarioRecompensa
    {
        public int IdUsuario { get; set; }
        public int IdRecompensa { get; set; }
        public DateTime FechaCanje { get; set; }
    }
}
