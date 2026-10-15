namespace TwitterClone.Domain.Entities {
    public class FriendRequestNotification : Notification {
        public FriendRequestNotification(Guid requestId) : base("FriendRequest") { 
            RequestId = requestId;
        }

        public Guid RequestId { get; set; }

        public void AddMessage(string message) {
            Message = message;
        }

        public override string GetMessage() {
            return $"user With ID {RequestId} sent friend request";
        }
    }
}
