using System;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class SolicitudRecogida
    {
        public int IdSolicitud { get; set; }
        public int IdUsuario { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string TipoMaterial { get; set; } = string.Empty;
        public DateTime FechaHoraSolicitada { get; set; }
        public string Observaciones { get; set; } = string.Empty;
        public string Estado { get; set; } = SolicitudRecogidaEstados.Pendiente;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaHoraAgendada { get; set; }
        public DateTime? FechaCompletada { get; set; }
        public int? IdRecolectorAsignado { get; set; }
        public string ComentarioRecolector { get; set; } = string.Empty;
        public double PesoKg { get; set; }
        public int PuntosOtorgados { get; set; }
    }
}
