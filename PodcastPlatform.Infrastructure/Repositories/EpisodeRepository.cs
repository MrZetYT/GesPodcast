using Microsoft.EntityFrameworkCore;
using PodcastPlatform.Core.Enums;
using PodcastPlatform.Core.Models;
using PodcastPlatform.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PodcastPlatform.Infrastructure.Repositories
{
    public class EpisodeRepository : Repository<Episode>
    {
        public EpisodeRepository(PodcastDbContext context) : base(context) { }

        public async Task<IEnumerable<Episode>> GetByPodcastIdAsync(int podcastId)
        {
            return await _dbSet
                .Include(e => e.AudioFile)
                .Where(e => e.PodcastId == podcastId)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Episode>> GetByStatusAsync(EpisodeStatus status)
        {
            return await _dbSet
                .Include(e => e.Podcast)
                .Include(e => e.AudioFile)
                .Where(e => e.Status == status)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Episode>> GetPublishedEpisodesAsync(int skip, int take)
        {
            return await _dbSet
                .Include(e => e.Podcast)
                .Include(e => e.AudioFile)
                .Where(e => e.Status == EpisodeStatus.Published)
                .OrderByDescending(e => e.PublishedAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public override async Task<Episode> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(e => e.Podcast)
                    .ThenInclude(p => p.Owner)
                .Include(e => e.AudioFile)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task UpdateStatusAsync(int episodeId, EpisodeStatus newStatus)
        {
            var episode = await GetByIdAsync(episodeId);
            if (episode != null)
            {
                episode.Status = newStatus;

                if (newStatus == EpisodeStatus.Published && !episode.PublishedAt.HasValue)
                {
                    episode.PublishedAt = System.DateTime.UtcNow;
                }

                await UpdateAsync(episode);
            }
        }
    }
}
