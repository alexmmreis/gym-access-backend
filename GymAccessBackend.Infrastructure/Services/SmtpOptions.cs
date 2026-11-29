namespace GymAccessBackend.Infrastructure.Services
{
    public class SmtpOptions
    {
        public bool Enabled { get; set; }
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;
        public string User { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromName { get; set; } = "Gym Access";
    }
}
