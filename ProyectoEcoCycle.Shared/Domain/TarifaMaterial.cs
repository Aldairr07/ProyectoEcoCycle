using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class TarifaMaterial
    {
        public int IdTarifa { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public int PuntosPorKg { get; set; }
        public bool Activo { get; set; } = true;
    }
}
