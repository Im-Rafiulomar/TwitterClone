namespace TwitterClone.Domain.Entities {
    public class SystemNotification : Notification {
        public SystemNotification() : base("Notification") {}

        public void AddMessage(string message) {
            Message = message;
        }

        public override string GetMessage()
        {
            return $"System is send notification";
        }
    }
}
