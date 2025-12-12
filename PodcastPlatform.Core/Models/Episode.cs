using PodcastPlatform.Core.Enums;
using System;
using System.Collections.Generic;

namespace PodcastPlatform.Core.Models
{
    public class Episode : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public double DurationSeconds { get; set; }
        public string AudioFilePath { get; set; }
        public EpisodeStatus Status { get; set; } = EpisodeStatus.Draft;
        public DateTime? PublishedAt { get; set; }
        public int? EpisodeNumber { get; set; }
        public int? SeasonNumber { get; set; }
        public string CoverImageUrl { get; set; }
        public string Tags { get; set; }
        public int PodcastId { get; set; }
        public virtual Podcast Podcast { get; set; }
        public virtual AudioFile AudioFile { get; set; }
        public string StatusDisplay => Status switch
        {
            EpisodeStatus.Draft => "Черновик",
            EpisodeStatus.InReview => "На утверждении",
            EpisodeStatus.Published => "Опубликован",
            EpisodeStatus.Archived => "Архив",
            _ => "Неизвестно"
        };
        public string FormattedDuration
        {
            get
            {
                var timeSpan = TimeSpan.FromSeconds(DurationSeconds);
                return $"{(int)timeSpan.TotalMinutes:D2}:{timeSpan.Seconds:D2}";
            }
        }
    }
}