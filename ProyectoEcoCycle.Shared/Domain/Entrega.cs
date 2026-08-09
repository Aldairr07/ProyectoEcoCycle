using System;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class Entrega
    {
        public int IdEntrega { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string Estado { get; set; } = EntregaEstados.Pendiente;
        public int IdUsuario { get; set; }
        public int IdMaterial { get; set; }
        public int PuntosCalculados { get; set; }
        public string Observaciones { get; set; } = string.Empty;
        public DateTime? FechaRevision { get; set; }
        public int? IdAdministradorRevision { get; set; }
        public string ComentarioRevision { get; set; } = string.Empty;
        public int IdPunto { get; set; }
    }
}
