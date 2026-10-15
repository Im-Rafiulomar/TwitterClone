namespace TwitterClone.Domain.Entities
{
    public class Like : BaseEntity {
        private Guid _userId;
        private Guid _tweetId;

        public Like(Guid _userId, Guid _tweetId) : base(new Guid()) { 
            
            this._userId = _userId;
            this._tweetId = _tweetId;
            
        }
        
        public Guid UserId { 
            get { return _userId; }
        }

        public Guid TweetId {
            get { return _tweetId; }
        }
    }
}
