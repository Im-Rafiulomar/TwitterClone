namespace TwitterClone.Domain.Entities
{
    public class Notification : BaseEntity {

        private string _type;
        private string _message;
        private bool _isRead;

        public Notification(string notificationType) : base (Guid.NewGuid()){ 
           _type = notificationType;
        }

        public string Type {
            get { return _type; }
            set { _type = value; }
        }

        public bool IsRead {
            get { return _isRead; }
            set { _isRead = value; }
        }
        
        protected string Message {
            get { return _message; }
            set {_message = value; }
        }

        public override string DescribeRecord()
        {
            return $"Notification Class: Notification Type: {Type}, Message: {Message}, IsRead: {IsRead}";
        }
    }
}
