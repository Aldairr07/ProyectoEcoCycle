using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class Notificacion
    {
        public int IdNotificacion { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.Now;

        public bool Leida { get; set; } = false;

        public int IdUsuario { get; set; }
    }
}
