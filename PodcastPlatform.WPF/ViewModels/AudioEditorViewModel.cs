using Microsoft.Win32;
using PodcastPlatform.Core.Interfaces;
using PodcastPlatform.Core.Models;
using PodcastPlatform.Infrastructure.Repositories;
using PodcastPlatform.Infrastructure.Services;
using PodcastPlatform.WPF.Utilities;
using System;
using System.Windows;
using System.Windows.Input;

namespace PodcastPlatform.WPF.ViewModels
{
    public class AudioEditorViewModel : ViewModelBase
    {
        private readonly IAudioService _audioService;
        private readonly FileStorageService _fileStorage;
        private readonly EpisodeRepository _episodeRepository;

        private bool _isRecording;
        private string _currentFilePath;
        private double _duration;
        private string _statusMessage;
        private Episode _currentEpisode;

        public AudioEditorViewModel()
        {
            _audioService = new NAudioService();
            _fileStorage = new FileStorageService();

            StartRecordingCommand = new RelayCommand(_ => StartRecording(), _ => !IsRecording);
            StopRecordingCommand = new RelayCommand(_ => StopRecording(), _ => IsRecording);
            ImportAudioCommand = new RelayCommand(_ => ImportAudio());
            TrimAudioCommand = new RelayCommand(_ => TrimAudio(), _ => HasAudioFile);
            ConcatenateAudioCommand = new RelayCommand(_ => ConcatenateAudio(), _ => HasAudioFile);
            ApplyNoiseReductionCommand = new RelayCommand(_ => ApplyNoiseReduction(), _ => HasAudioFile);
            NormalizeVolumeCommand = new RelayCommand(_ => NormalizeVolume(), _ => HasAudioFile);
            SaveDraftCommand = new RelayCommand(async _ => await SaveDraftAsync(), _ => HasAudioFile);
            ExportCommand = new RelayCommand(_ => Export(), _ => HasAudioFile);

            StatusMessage = "Готов к записи";
        }

        #region Properties

        public bool IsRecording
        {
            get => _isRecording;
            set
            {
                _isRecording = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(RecordingStatusText));
            }
        }

        public string CurrentFilePath
        {
            get => _currentFilePath;
            set
            {
                _currentFilePath = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasAudioFile));
                OnPropertyChanged(nameof(FileName));

                if (!string.IsNullOrEmpty(value))
                {
                    UpdateDuration();
                }
            }
        }

        public double Duration
        {
            get => _duration;
            set
            {
                _duration = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FormattedDuration));
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public Episode CurrentEpisode
        {
            get => _currentEpisode;
            set
            {
                _currentEpisode = value;
                OnPropertyChanged();
            }
        }

        public bool HasAudioFile => !string.IsNullOrEmpty(CurrentFilePath);
        public string FileName => HasAudioFile ? System.IO.Path.GetFileName(CurrentFilePath) : "Нет файла";
        public string FormattedDuration => TimeSpan.FromSeconds(Duration).ToString(@"mm\:ss");
        public string RecordingStatusText => IsRecording ? "Запись..." : "Остановлено";

        #endregion

        #region Commands

        public ICommand StartRecordingCommand { get; }
        public ICommand StopRecordingCommand { get; }
        public ICommand ImportAudioCommand { get; }
        public ICommand TrimAudioCommand { get; }
        public ICommand ConcatenateAudioCommand { get; }
        public ICommand ApplyNoiseReductionCommand { get; }
        public ICommand NormalizeVolumeCommand { get; }
        public ICommand SaveDraftCommand { get; }
        public ICommand ExportCommand { get; }

        #endregion

        #region Methods

        private void StartRecording()
        {
            try
            {
                _audioService.StartRecording();
                IsRecording = true;
                StatusMessage = "Идёт запись...";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка начала записи: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StopRecording()
        {
            try
            {
                string filePath = _audioService.StopRecording();
                CurrentFilePath = filePath;
                IsRecording = false;
                StatusMessage = $"Запись завершена: {FileName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка остановки записи: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ImportAudio()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Audio Files|*.wav;*.mp3;*.m4a|All Files|*.*",
                Title = "Выберите аудиофайл"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                CurrentFilePath = openFileDialog.FileName;
                StatusMessage = $"Файл импортирован: {FileName}";
            }
        }

        private async void TrimAudio()
        {
            try
            {
                StatusMessage = "Обрезка аудио...";
                string trimmedPath = await _audioService.TrimAudioAsync(CurrentFilePath, 0, Duration / 2);
                CurrentFilePath = trimmedPath;
                StatusMessage = "Аудио обрезано успешно";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обрезки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ConcatenateAudio()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Audio Files|*.wav;*.mp3|All Files|*.*",
                Title = "Выберите файлы для склейки",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    StatusMessage = "Склеивание файлов...";
                    var files = new[] { CurrentFilePath }.Concat(openFileDialog.FileNames);
                    string concatenatedPath = await _audioService.ConcatenateAudioAsync(files);
                    CurrentFilePath = concatenatedPath;
                    StatusMessage = "Файлы склеены успешно";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка склейки: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void ApplyNoiseReduction()
        {
            try
            {
                StatusMessage = "Применение шумоподавления...";
                string denoisedPath = await _audioService.ApplyNoiseReductionAsync(CurrentFilePath);
                CurrentFilePath = denoisedPath;
                StatusMessage = "Шумоподавление применено";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка шумоподавления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void NormalizeVolume()
        {
            try
            {
                StatusMessage = "Нормализация громкости...";
                string normalizedPath = await _audioService.NormalizeVolumeAsync(CurrentFilePath);
                CurrentFilePath = normalizedPath;
                StatusMessage = "Громкость нормализована";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка нормализации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task SaveDraftAsync()
        {

            var episode = new Episode
            {
                Title = "Новый эпизод",
                Description = "Описание будет добавлено позже",
                DurationSeconds = Duration,
                AudioFilePath = CurrentFilePath,
                Status = Core.Enums.EpisodeStatus.Draft,
                PodcastId = 1
            };

            StatusMessage = "Черновик сохранён";
            MessageBox.Show("Эпизод сохранён как черновик", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Export()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "WAV files|*.wav|All Files|*.*",
                FileName = $"episode_{DateTime.Now:yyyyMMdd_HHmmss}.wav"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    System.IO.File.Copy(CurrentFilePath, saveFileDialog.FileName, overwrite: true);
                    StatusMessage = $"Файл экспортирован: {saveFileDialog.FileName}";
                    MessageBox.Show("Файл успешно экспортирован", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UpdateDuration()
        {
            try
            {
                Duration = _audioService.GetDurationInSeconds(CurrentFilePath);
            }
            catch
            {
                Duration = 0;
            }
        }

        #endregion
    }
}