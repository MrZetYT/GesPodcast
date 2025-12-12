using Microsoft.EntityFrameworkCore;
using PodcastPlatform.Core.Models;
using PodcastPlatform.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PodcastPlatform.Infrastructure.Repositories
{
    public class PodcastRepository : Repository<Podcast>
    {
        public PodcastRepository(PodcastDbContext context) : base(context) { }

        public async Task<IEnumerable<Podcast>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Include(p => p.Episodes)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public override async Task<Podcast> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Episodes)
                    .ThenInclude(e => e.AudioFile)
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Podcast>> GetByCategoryAsync(string category)
        {
            return await _dbSet
                .Include(p => p.Episodes)
                .Where(p => p.Category == category)
                .ToListAsync();
        }
    }
}
