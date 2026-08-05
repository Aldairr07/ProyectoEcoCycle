using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEcoCycle.Shared.Domain
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public int Puntos { get; set; }
        public string Rol { get; set; } = UsuarioRoles.Usuario;
        public string? FotoPerfil { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
