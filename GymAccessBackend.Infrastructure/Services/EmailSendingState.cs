namespace GymAccessBackend.Infrastructure.Services
{
    // Runtime switch for email delivery; starts from Smtp:Enabled and is lost on restart.
    public class EmailSendingState
    {
        private volatile bool _enabled;

        public EmailSendingState(bool enabled)
        {
            _enabled = enabled;
        }

        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }
    }
}
