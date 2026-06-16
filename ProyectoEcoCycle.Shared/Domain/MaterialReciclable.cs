using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class MaterialReciclable
    {
        public int IdMaterial { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public double Peso { get; set; }
    }
}
