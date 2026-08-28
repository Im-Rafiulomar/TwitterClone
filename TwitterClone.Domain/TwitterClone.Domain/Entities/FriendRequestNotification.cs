namespace TwitterClone.Domain.Entities {
    public class FriendRequestNotification : Notification {
        public FriendRequestNotification(Guid requestId) : base("FriendRequest") { 
            RequestId = requestId;
        }

        public Guid RequestId { get; set; }

        public void AddMessage(string message) {
            Message = message;
        }
    }
}
