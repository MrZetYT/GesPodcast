namespace PodcastPlatform.Core.Models
{
    public class AudioFile : BaseEntity
    {
        public string FilePath { get; set; }
        public double DurationSeconds { get; set; }
        public string Format { get; set; }
        public long FileSizeBytes { get; set; }
        public int SampleRate { get; set; }
        public int? Bitrate { get; set; }
        public int? EpisodeId { get; set; }
        public virtual Episode Episode { get; set; }
    }
}