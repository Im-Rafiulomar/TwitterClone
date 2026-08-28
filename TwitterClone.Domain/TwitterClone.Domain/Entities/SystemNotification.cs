namespace TwitterClone.Domain.Entities {
    public class SystemNotification : Notification {
        SystemNotification(Guid _systemId) : base("Notification") {
            SystemId = _systemId;
        }

        public Guid SystemId {  get; set; }

        public void AddMessage(string message) {
            Message = message;
        }
    }
}
