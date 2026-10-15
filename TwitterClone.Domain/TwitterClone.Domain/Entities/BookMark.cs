namespace TwitterClone.Domain.Entities
{
    public class BookMark: BaseEntity {
        private string _bookmarkContent;

        public BookMark(Guid _tweetId, string _bookmarkContent) : base(new Guid()) { 
            this._bookmarkContent = _bookmarkContent;
        }

        public string BookmarkContent {
            get { return _bookmarkContent; }
            set { _bookmarkContent = value; }
        }
    }
}
