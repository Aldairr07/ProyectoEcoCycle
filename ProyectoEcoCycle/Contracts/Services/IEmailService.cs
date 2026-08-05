namespace ProyectoEcoCycle.Contracts.Services
{
    public interface IEmailService
    {
        Task EnviarCorreoAsync(
            string destinatario,
            string asunto,
            string mensajeHtml);
    }
}