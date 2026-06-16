using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class EmpresaRecolectora
    {
        public int IdEmpresa { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public double Capacidad { get; set; }
    }
}
