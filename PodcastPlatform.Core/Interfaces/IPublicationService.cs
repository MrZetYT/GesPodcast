using PodcastPlatform.Core.Models;
using PodcastPlatform.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PodcastPlatform.Core.Interfaces
{
    public interface IPublicationService
    {
        Task<PublicationResult> PublishEpisodeAsync(Episode episode, IEnumerable<PublicationPlatform> platforms);
        Task<bool> UnpublishEpisodeAsync(int episodeId, PublicationPlatform platform);
        Task SchedulePublicationAsync(Episode episode, DateTime publishDate, IEnumerable<PublicationPlatform> platforms);
    }
    public class PublicationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Dictionary<PublicationPlatform, bool> PlatformResults { get; set; }
    }
}
