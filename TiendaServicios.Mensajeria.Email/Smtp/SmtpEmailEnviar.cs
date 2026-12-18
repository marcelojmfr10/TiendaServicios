using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Threading.Tasks;

namespace TiendaServicios.Mensajeria.Email.Smtp
{
    public class SmtpEmailEnviar : IEmailEnviar
    {
        private readonly SmtpOptions _options;

        public SmtpEmailEnviar(IOptions<SmtpOptions> options)
        {
            _options = options.Value;
        }

        public async Task<(bool resultado, string erroMessage)> EnviarEmail(EmailData data)
        {
            try
            {
                var mensaje = new MimeMessage();
                mensaje.From.Add(new MailboxAddress(_options.FromName, _options.FromEmail));
                mensaje.To.Add(new MailboxAddress(data.NombreDestinatario ?? data.EmailDestinatario, data.EmailDestinatario));
                mensaje.Subject = data.Titulo;
                mensaje.Body = new BodyBuilder { TextBody = data.Contenido, HtmlBody = data.Contenido }.ToMessageBody();

                using var cliente = new SmtpClient();
                var seguridad = _options.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None;
                await cliente.ConnectAsync(_options.Host, _options.Port, seguridad);
                if (!string.IsNullOrEmpty(_options.User))
                {
                    await cliente.AuthenticateAsync(_options.User, _options.Password);
                }
                await cliente.SendAsync(new SmtpSendRequest(mensaje));
                await cliente.DisconnectAsync(true);

                return (true, null);
            }
            catch (Exception e)
            {
                return (false, e.Message);
            }
        }
    }
}
