namespace TwitterClone.Domain.Entities
{
    public class Follow: BaseEntity {
        
        private Guid _userId;
        private Guid _followerId;

        public Follow(Guid _userId, Guid _followerId) : base(new Guid()) {
            this._userId = _userId;
            this._followerId = _followerId;
        }

        public Guid UserId {
            get { return _userId; }
        }

        public Guid FollowerId {
            get { return _followerId; }
        }
    }
}
