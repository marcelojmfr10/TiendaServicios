using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaServicios.Mensajeria.Email.Smtp;
using TiendaServicios.RabbitMQ.Bus.BusRabbit;
using TiendaServicios.RabbitMQ.Bus.EventoQueue;

namespace TiendaServicios.Api.Autor.ManejadorRabbit
{
    public class EmailEventoManejador : IEventoManejador<EmailEventoQueue>
    {
        private readonly ILogger<EmailEventoManejador> _logger;
        private readonly IEmailEnviar _emailEnviar;

        public EmailEventoManejador()
        {

        }
        public EmailEventoManejador(ILogger<EmailEventoManejador> logger, IEmailEnviar emailEnviar)
        {
            _logger = logger;
            _emailEnviar = emailEnviar;
        }

        public async Task Handle(EmailEventoQueue @event)
        {
            _logger.LogInformation($"Este es el valor que consumo desde RabbitMQ {@event.Titulo}");
            var objData = new EmailData();
            objData.Contenido = @event.Contenido;
            objData.EmailDestinatario = @event.Destinatario;
            objData.NombreDestinatario = @event.Destinatario;
            objData.Titulo = @event.Titulo;

            var resultado = await _emailEnviar.EnviarEmail(objData);
            if (!resultado.resultado)
            {
                _logger.LogError("No se pudo enviar el email a {Destinatario}: {Error}", @event.Destinatario, resultado.erroMessage);
            }
        }
    }
}
