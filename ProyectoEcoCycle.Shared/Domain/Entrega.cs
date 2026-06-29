using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class Entrega
    {
        public int IdEntrega { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int IdUsuario { get; set; }
        public int IdMaterial { get; set; }
    }
}
