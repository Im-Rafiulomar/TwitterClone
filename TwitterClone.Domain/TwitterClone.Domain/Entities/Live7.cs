using System;
using System.Collections.Generic;
using System.Text;

namespace TwitterClone.Domain.Entities
{
    public class Live7
    {
        public void Run() {
            var likeNotification = new LikeNotification(Guid.NewGuid());
            var describe = likeNotification.DescribeRecord();
            Console.WriteLine(describe);

            // save
        }

        public void CreateCommentNotification() {
            var commentNotification = new CommentNotification();
            
            //save
        }
    }
}
