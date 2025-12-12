using PodcastPlatform.Core.Enums;
using PodcastPlatform.Core.Interfaces;
using PodcastPlatform.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PodcastPlatform.Infrastructure.Services
{
    public class PublicationService : IPublicationService
    {
        private readonly Dictionary<PublicationPlatform, IPlatformPublisher> _publishers;

        public PublicationService()
        {
            _publishers = new Dictionary<PublicationPlatform, IPlatformPublisher>
            {
                { PublicationPlatform.Spotify, new SpotifyPublisher() },
                { PublicationPlatform.ApplePodcasts, new ApplePodcastsPublisher() },
                { PublicationPlatform.GooglePodcasts, new GooglePodcastsPublisher() },
                { PublicationPlatform.RSS, new RssPublisher() },
                { PublicationPlatform.Telegram, new TelegramPublisher() }
            };
        }

        public async Task<PublicationResult> PublishEpisodeAsync(
            Episode episode,
            IEnumerable<PublicationPlatform> platforms)
        {
            var result = new PublicationResult
            {
                PlatformResults = new Dictionary<PublicationPlatform, bool>()
            };

            var tasks = platforms.Select(async platform =>
            {
                if (_publishers.TryGetValue(platform, out var publisher))
                {
                    try
                    {
                        bool success = await publisher.PublishAsync(episode);
                        result.PlatformResults[platform] = success;
                        return success;
                    }
                    catch (Exception ex)
                    {
                        result.PlatformResults[platform] = false;
                        Console.WriteLine($"Ошибка публикации на {platform}: {ex.Message}");
                        return false;
                    }
                }

                result.PlatformResults[platform] = false;
                return false;
            });

            var results = await Task.WhenAll(tasks);

            result.Success = results.All(r => r);
            result.Message = result.Success
                ? "Эпизод успешно опубликован на всех платформах"
                : $"Опубликовано на {results.Count(r => r)} из {platforms.Count()} платформ";

            return result;
        }

        public async Task<bool> UnpublishEpisodeAsync(int episodeId, PublicationPlatform platform)
        {
            if (_publishers.TryGetValue(platform, out var publisher))
            {
                return await publisher.UnpublishAsync(episodeId);
            }
            return false;
        }

        public async Task SchedulePublicationAsync(
            Episode episode,
            DateTime publishDate,
            IEnumerable<PublicationPlatform> platforms)
        {
            await Task.Run(() =>
            {
                var delay = publishDate - DateTime.UtcNow;
                if (delay.TotalMilliseconds > 0)
                {
                    Console.WriteLine($"Публикация запланирована на {publishDate:g}");
                }
                else
                {
                    Console.WriteLine("Дата публикации в прошлом, публикуем сейчас");
                }
            });
        }
    }

    #region Platform Publishers (Strategy Pattern)

    public interface IPlatformPublisher
    {
        Task<bool> PublishAsync(Episode episode);
        Task<bool> UnpublishAsync(int episodeId);
    }

    internal class SpotifyPublisher : IPlatformPublisher
    {
        public async Task<bool> PublishAsync(Episode episode)
        {
            await Task.Delay(500);
            Console.WriteLine($"[Spotify] Публикация эпизода: {episode.Title}");
            return true;
        }

        public async Task<bool> UnpublishAsync(int episodeId)
        {
            await Task.Delay(300);
            Console.WriteLine($"[Spotify] Удаление эпизода ID: {episodeId}");
            return true;
        }
    }

    internal class ApplePodcastsPublisher : IPlatformPublisher
    {
        public async Task<bool> PublishAsync(Episode episode)
        {
            await Task.Delay(600);
            Console.WriteLine($"[Apple Podcasts] Публикация эпизода: {episode.Title}");
            return true;
        }

        public async Task<bool> UnpublishAsync(int episodeId)
        {
            await Task.Delay(400);
            Console.WriteLine($"[Apple Podcasts] Удаление эпизода ID: {episodeId}");
            return true;
        }
    }

    internal class GooglePodcastsPublisher : IPlatformPublisher
    {
        public async Task<bool> PublishAsync(Episode episode)
        {
            await Task.Delay(450);
            Console.WriteLine($"[Google Podcasts] Публикация эпизода: {episode.Title}");
            return true;
        }

        public async Task<bool> UnpublishAsync(int episodeId)
        {
            await Task.Delay(350);
            Console.WriteLine($"[Google Podcasts] Удаление эпизода ID: {episodeId}");
            return true;
        }
    }

    internal class RssPublisher : IPlatformPublisher
    {
        public async Task<bool> PublishAsync(Episode episode)
        {
            await Task.Delay(200);
            Console.WriteLine($"[RSS Feed] Добавление эпизода в фид: {episode.Title}");
            return true;
        }

        public async Task<bool> UnpublishAsync(int episodeId)
        {
            await Task.Delay(150);
            Console.WriteLine($"[RSS Feed] Удаление эпизода из фида ID: {episodeId}");
            return true;
        }
    }

    internal class TelegramPublisher : IPlatformPublisher
    {
        public async Task<bool> PublishAsync(Episode episode)
        {
            await Task.Delay(300);
            Console.WriteLine($"[Telegram] Отправка уведомления о новом эпизоде: {episode.Title}");
            return true;
        }

        public async Task<bool> UnpublishAsync(int episodeId)
        {
            await Task.Delay(200);
            Console.WriteLine($"[Telegram] Удаление поста о эпизоде ID: {episodeId}");
            return true;
        }
    }

    #endregion
}