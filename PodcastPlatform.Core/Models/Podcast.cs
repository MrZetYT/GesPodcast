using System.Collections.Generic;
using System.Linq;

namespace PodcastPlatform.Core.Models
{
    public class Podcast : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string CoverImageUrl { get; set; }
        public string Category { get; set; }
        public string Language { get; set; } = "ru";
        public bool IsExplicit { get; set; }
        public string RssFeedUrl { get; set; }
        public int UserId { get; set; }
        public virtual User Owner { get; set; }

        public virtual ICollection<Episode> Episodes { get; set; } = new List<Episode>();
        public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
        public int PublishedEpisodesCount =>
            Episodes?.Count(e => e.Status == Enums.EpisodeStatus.Published) ?? 0;
        public Episode LatestEpisode =>
            Episodes?.Where(e => e.Status == Enums.EpisodeStatus.Published)
                    .OrderByDescending(e => e.PublishedAt)
                    .FirstOrDefault();
    }
}