using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class PuntoRecoleccion
    {
        public int IdPunto { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string UbicacionGps { get; set; } = string.Empty;
        public int IdEmpresa { get; set; }
    }
}
