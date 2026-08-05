using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Models;

namespace ProyectoEcoCycle.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }

        public async Task EnviarCorreoAsync(
            string destinatario,
            string asunto,
            string mensajeHtml)
        {
            var mensaje = new MimeMessage();

            mensaje.From.Add(
                new MailboxAddress("EcoCycle", _settings.Correo));

            mensaje.To.Add(
                MailboxAddress.Parse(destinatario));

            mensaje.Subject = asunto;

            mensaje.Body = new BodyBuilder
            {
                HtmlBody = mensajeHtml
            }.ToMessageBody();

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _settings.Host,
                _settings.Port,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _settings.Correo,
                _settings.Password);

            await smtp.SendAsync(mensaje);

            await smtp.DisconnectAsync(true);
        }
    }
}