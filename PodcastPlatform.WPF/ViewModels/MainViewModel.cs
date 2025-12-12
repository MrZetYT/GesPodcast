using PodcastPlatform.Core.Interfaces;
using PodcastPlatform.Core.Models;
using PodcastPlatform.Infrastructure.Repositories;
using PodcastPlatform.WPF.Utilities;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace PodcastPlatform.WPF.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly PodcastRepository _podcastRepository;
        private readonly UserRepository _userRepository;
        private ViewModelBase _currentView;
        private User _currentUser;
        private ObservableCollection<Podcast> _podcasts;

        public MainViewModel(
            PodcastRepository podcastRepository,
            UserRepository userRepository)
        {
            _podcastRepository = podcastRepository;
            _userRepository = userRepository;

            NavigateToAudioEditorCommand = new RelayCommand(_ => CurrentView = new AudioEditorViewModel());
            NavigateToEpisodesCommand = new RelayCommand(_ => CurrentView = new EpisodeListViewModel());
            NavigateToDashboardCommand = new RelayCommand(_ => LoadDashboard());
            LoadPodcastsCommand = new RelayCommand(async _ => await LoadPodcastsAsync());

            LoadCurrentUserAsync();
            LoadPodcastsAsync();
        }

        #region Properties

        public ViewModelBase CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(WelcomeMessage));
            }
        }

        public ObservableCollection<Podcast> Podcasts
        {
            get => _podcasts;
            set
            {
                _podcasts = value;
                OnPropertyChanged();
            }
        }

        public string WelcomeMessage =>
            CurrentUser != null
                ? $"Добро пожаловать, {CurrentUser.FullName ?? CurrentUser.Username}!"
                : "Добро пожаловать!";

        #endregion

        #region Commands

        public ICommand NavigateToAudioEditorCommand { get; }
        public ICommand NavigateToEpisodesCommand { get; }
        public ICommand NavigateToDashboardCommand { get; }
        public ICommand LoadPodcastsCommand { get; }

        #endregion

        #region Methods

        private async void LoadCurrentUserAsync()
        {
            var users = await _userRepository.GetAllAsync();
            CurrentUser = users.FirstOrDefault();
        }

        private async System.Threading.Tasks.Task LoadPodcastsAsync()
        {
            if (CurrentUser != null)
            {
                var podcasts = await _podcastRepository.GetByUserIdAsync(CurrentUser.Id);
                Podcasts = new ObservableCollection<Podcast>(podcasts);
            }
        }

        private void LoadDashboard()
        {
            CurrentView = null;
        }

        #endregion
    }
}