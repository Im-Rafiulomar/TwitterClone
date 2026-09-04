using System;
using System.Collections.Generic;
using System.Text;

namespace TwitterClone.Domain.Entities
{
    public class MentionNotification: Notification {
        public MentionNotification(Guid mentionByUserId) : base("Mention") {
            MentionByUserId = mentionByUserId;
        }

        public Guid MentionByUserId {  get; set; }

        public override string DescribeRecord() {
            var baseRecord = base.DescribeRecord();
            return $"{baseRecord}, MentionByUserId: {MentionByUserId}";
        }

        public override string GetMessage() {
            return $"Mentioned by user: {MentionByUserId}";
        }
    }
}
