namespace TwitterClone.Domain.Entities
{
    public class ReTweet : BaseEntity {

        private Guid _authorId;
        private string _content;
        private DateTime _retweetAt;

        public ReTweet(Guid _authorId, string _content) : base(new Guid()) { 
            this._authorId = _authorId;
            this._content = _content;
        }


        public DateTime RetweetAt { 
            get { return _retweetAt; }
            set { _retweetAt = value; }
        }

        public Guid AuthorId
        {
            get { return _authorId; }
        }

        public string Content
        {
            get { return _content; }
            set { _content = value; }
        }
    }
}
