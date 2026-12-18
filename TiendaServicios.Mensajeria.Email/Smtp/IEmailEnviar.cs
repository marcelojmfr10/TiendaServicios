using System.Threading.Tasks;

namespace TiendaServicios.Mensajeria.Email.Smtp
{
    public interface IEmailEnviar
    {
        Task<(bool resultado, string erroMessage)> EnviarEmail(EmailData data);
    }
}
