using PodcastPlatform.Core.Enums;
using PodcastPlatform.Core.Models;
using PodcastPlatform.Infrastructure.Repositories;
using PodcastPlatform.WPF.Utilities;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace PodcastPlatform.WPF.ViewModels
{
    public class EpisodeListViewModel : ViewModelBase
    {
        private readonly EpisodeRepository _episodeRepository;
        private readonly PodcastRepository _podcastRepository;

        private ObservableCollection<Episode> _episodes;
        private Episode _selectedEpisode;
        private EpisodeStatus? _filterStatus;
        private Podcast _selectedPodcast;

        public EpisodeListViewModel()
        {
            _episodes = new ObservableCollection<Episode>();

            LoadEpisodesCommand = new RelayCommand(async _ => await LoadEpisodesAsync());
            CreateNewEpisodeCommand = new RelayCommand(_ => CreateNewEpisode());
            EditEpisodeCommand = new RelayCommand(_ => EditEpisode(), _ => SelectedEpisode != null);
            DeleteEpisodeCommand = new RelayCommand(async _ => await DeleteEpisodeAsync(), _ => SelectedEpisode != null);
            ChangeStatusCommand = new RelayCommand(async param => await ChangeEpisodeStatusAsync(param));
            FilterByStatusCommand = new RelayCommand(param => FilterByStatus(param));

            LoadEpisodesAsync();
        }

        #region Properties

        public ObservableCollection<Episode> Episodes
        {
            get => _episodes;
            set
            {
                _episodes = value;
                OnPropertyChanged();
            }
        }

        public Episode SelectedEpisode
        {
            get => _selectedEpisode;
            set
            {
                _selectedEpisode = value;
                OnPropertyChanged();
            }
        }

        public EpisodeStatus? FilterStatus
        {
            get => _filterStatus;
            set
            {
                _filterStatus = value;
                OnPropertyChanged();
                LoadEpisodesAsync();
            }
        }

        public Podcast SelectedPodcast
        {
            get => _selectedPodcast;
            set
            {
                _selectedPodcast = value;
                OnPropertyChanged();
                LoadEpisodesAsync();
            }
        }

        public EpisodeStatus[] AvailableStatuses => new[]
        {
            EpisodeStatus.Draft,
            EpisodeStatus.InReview,
            EpisodeStatus.Published,
            EpisodeStatus.Archived
        };

        #endregion

        #region Commands

        public ICommand LoadEpisodesCommand { get; }
        public ICommand CreateNewEpisodeCommand { get; }
        public ICommand EditEpisodeCommand { get; }
        public ICommand DeleteEpisodeCommand { get; }
        public ICommand ChangeStatusCommand { get; }
        public ICommand FilterByStatusCommand { get; }

        #endregion

        #region Methods

        private async System.Threading.Tasks.Task LoadEpisodesAsync()
        {
            var demoEpisodes = new[]
            {
                new Episode
                {
                    Id = 1,
                    Title = "Эпизод 1: Будущее подкастов",
                    Description = "Обсуждаем тренды индустрии",
                    DurationSeconds = 720,
                    Status = EpisodeStatus.Draft,
                    PodcastId = 1
                },
                new Episode
                {
                    Id = 2,
                    Title = "Эпизод 2: Голос и микрофоны",
                    Description = "Технические аспекты записи",
                    DurationSeconds = 1080,
                    Status = EpisodeStatus.InReview,
                    PodcastId = 1
                },
                new Episode
                {
                    Id = 3,
                    Title = "Эпизод 3: Как продвигать подкаст",
                    Description = "Маркетинг и аудитория",
                    DurationSeconds = 1320,
                    Status = EpisodeStatus.Published,
                    PublishedAt = System.DateTime.UtcNow.AddDays(-2),
                    PodcastId = 1
                }
            };

            var filteredEpisodes = demoEpisodes.AsEnumerable();

            if (FilterStatus.HasValue)
            {
                filteredEpisodes = filteredEpisodes.Where(e => e.Status == FilterStatus.Value);
            }

            if (SelectedPodcast != null)
            {
                filteredEpisodes = filteredEpisodes.Where(e => e.PodcastId == SelectedPodcast.Id);
            }

            Episodes = new ObservableCollection<Episode>(filteredEpisodes);
        }

        private void CreateNewEpisode()
        {
            MessageBox.Show("Функция создания нового эпизода", "Создание",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EditEpisode()
        {
            if (SelectedEpisode == null) return;

            MessageBox.Show($"Редактирование эпизода: {SelectedEpisode.Title}", "Редактирование",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async System.Threading.Tasks.Task DeleteEpisodeAsync()
        {
            if (SelectedEpisode == null) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить эпизод \"{SelectedEpisode.Title}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                Episodes.Remove(SelectedEpisode);
                MessageBox.Show("Эпизод удалён", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async System.Threading.Tasks.Task ChangeEpisodeStatusAsync(object parameter)
        {
            if (SelectedEpisode == null || parameter == null) return;

            if (parameter is EpisodeStatus newStatus)
            {
                SelectedEpisode.Status = newStatus;

                if (newStatus == EpisodeStatus.Published && !SelectedEpisode.PublishedAt.HasValue)
                {
                    SelectedEpisode.PublishedAt = System.DateTime.UtcNow;
                }

                OnPropertyChanged(nameof(Episodes));

                MessageBox.Show($"Статус изменён на: {SelectedEpisode.StatusDisplay}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void FilterByStatus(object parameter)
        {
            if (parameter == null)
            {
                FilterStatus = null;
            }
            else if (parameter is EpisodeStatus status)
            {
                FilterStatus = status;
            }
        }

        #endregion
    }
}