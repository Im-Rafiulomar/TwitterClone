namespace TwitterClone.Domain.Entities {
    public sealed class LikeNotification : Notification {

        public LikeNotification(Guid likeByUserId): base("Like") {
            LikeUserId = likeByUserId;
        }

        public Guid LikeUserId { get; set; }

        public void AddMessage(string message) { 
            Message = message;
        }

        public override string DescribeRecord() {
            var baseRecord = base.DescribeRecord();
            return $"{baseRecord}, Notification Type: {Type}, Message: {Message}, IsRead: {IsRead}, LikeByUser: {LikeUserId}";
        }

        public override string GetMessage()
        {
            return $"user With ID {LikeUserId} liked your post.";
        }
    }
}
