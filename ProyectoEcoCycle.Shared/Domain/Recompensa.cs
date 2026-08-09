using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class Recompensa
    {
        public int IdRecompensa { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;
        public string CodigoCupon { get; set; } = string.Empty;
        public int PuntosNecesarios { get; set; }
        public bool Activa { get; set; } = true;
        public string? Imagen { get; set; }

    }
}
