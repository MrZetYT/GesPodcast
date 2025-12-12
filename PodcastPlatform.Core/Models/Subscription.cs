using PodcastPlatform.Core.Enums;
using System;

namespace PodcastPlatform.Core.Models
{
    public class Subscription : BaseEntity
    {
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public int PodcastId { get; set; }
        public virtual Podcast Podcast { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public SubscriptionStatus Status { get; set; }
        public decimal PricePerMonth { get; set; }
        public bool IsActive =>
            Status == SubscriptionStatus.Active &&
            (EndDate == null || EndDate > DateTime.UtcNow);
    }
}