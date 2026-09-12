using TwitterClone.Domain.Entities;

namespace Twitter.Test {
    public class Class9 {
        public void Run() {

            // upcasting
            BaseEntity likeNotification = new LikeNotification(Guid.NewGuid());

            var notifications = new List<Notification>() {
                new LikeNotification(Guid.NewGuid()),
                new CommentNotification(Guid.NewGuid()),
                new FriendRequestNotification(Guid.NewGuid()),
                new MentionNotification(Guid.NewGuid()),
                new SystemNotification()
            };

            foreach (var notification in notifications) { 
                Console.WriteLine(notification);
            }   
        }
    }
}
