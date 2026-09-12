namespace TwitterClone.Domain.Entities {
    public class User : BaseEntity, IFollowable, INotifiable {

        private string _firstName;
        private string _lastName;
        private string _email;
        private List<Guid> _followers = new List<Guid>();
        private List<Guid> _inComingNotifications = new List<Guid>();

        public User(): base(Guid.NewGuid()) {
            
        }

        public string FirstName {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string LastName {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public string Email {
            get { return _email; }
            set { _email = value; }
        }

        public void Follow(Guid userId) { 
            _followers.Add(userId);
        }

        public void UnFollow(Guid useId) {
            if (_followers.Contains(useId)) { 
                _followers.Remove(useId);
            }
        }

        public void AddNotification(Guid notificationId) {
            if (!_inComingNotifications.Contains(notificationId)) { 
                _inComingNotifications.Add(notificationId);
            }
        }
    }
}
