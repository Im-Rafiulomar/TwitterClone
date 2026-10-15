using System;
using System.Collections.Generic;
using System.Text;

namespace TwitterClone.Domain.Entities
{
    public class CommentNotification : Notification {
        public CommentNotification(Guid commentId) : base ("Comment") {
            CommentUserId = commentId;
        }

        public Guid CommentUserId { get; set; }

        public void AddMessage(string message) {
            Message = message;
        }

        public override string GetMessage() {
            return $"user With ID {CommentUserId} commented at your post.";
        }
    }
}
