namespace TwitterClone.Domain.Entities {
    public class Tweet : BaseEntity {

        private string _content;

        public Tweet(string content): base(Guid.NewGuid()) {
            _content = content;
        }

        public string Content {
            get { return _content; }
            set { _content = value; }
        }
    }
}
