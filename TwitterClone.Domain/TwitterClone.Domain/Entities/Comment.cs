namespace TwitterClone.Domain.Entities {
    public class Comment : BaseEntity {
        public Comment(string commentMessage) : base (new Guid()) {
            CommentMessage = commentMessage;
        }

        public string CommentMessage { get; set; }
    }
}
