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
        public string Estado { get; set; } = string.Empty;
        public string Municipio { get; set; } = string.Empty;
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public int IdEmpresa { get; set; }
    }
}
