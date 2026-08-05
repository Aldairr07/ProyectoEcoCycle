namespace ProyectoEcoCycle.Models
{
    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;

        public int Port { get; set; }

        public string Correo { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}