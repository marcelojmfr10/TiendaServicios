namespace TiendaServicios.Mensajeria.Email.Smtp
{
    public class SmtpOptions
    {
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 1025;
        // true => STARTTLS/SSL (ej. 587 en SMTP real); false => sin cifrado (Mailpit)
        public bool UseSsl { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public string FromEmail { get; set; } = "tienda@local.test";
        public string FromName { get; set; } = "Tienda Servicios";
    }
}
