using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using PodcastPlatform.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PodcastPlatform.Infrastructure.Services
{
    public class NAudioService : IAudioService
    {
        private WaveInEvent _waveIn;
        private WaveFileWriter _writer;
        private readonly string _outputFolder;
        private string _currentFilePath;

        public NAudioService()
        {
            _outputFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Recordings");
            Directory.CreateDirectory(_outputFolder);
        }

        #region Recording

        public void StartRecording()
        {
            if (_waveIn != null)
            {
                throw new InvalidOperationException("Запись уже идёт");
            }

            string fileName = $"record_{DateTime.Now:yyyyMMdd_HHmmss}.wav";
            _currentFilePath = Path.Combine(_outputFolder, fileName);

            _waveIn = new WaveInEvent
            {
                WaveFormat = new WaveFormat(44100, 16, 1) // 44.1kHz, 16-bit, моно
            };

            _writer = new WaveFileWriter(_currentFilePath, _waveIn.WaveFormat);

            _waveIn.DataAvailable += (s, a) =>
            {
                _writer.Write(a.Buffer, 0, a.BytesRecorded);
            };

            _waveIn.StartRecording();
        }

        public string StopRecording()
        {
            if (_waveIn == null)
            {
                return null;
            }

            _waveIn.StopRecording();
            _waveIn.Dispose();
            _writer?.Dispose();

            string filePath = _currentFilePath;

            _waveIn = null;
            _writer = null;
            _currentFilePath = null;

            return filePath;
        }

        #endregion

        #region Audio Analysis

        public double GetDurationInSeconds(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Аудиофайл не найден", filePath);
            }

            using var reader = new AudioFileReader(filePath);
            return reader.TotalTime.TotalSeconds;
        }

        #endregion

        #region Audio Editing

        public async Task<string> TrimAudioAsync(string inputPath, double startSeconds, double endSeconds)
        {
            return await Task.Run(() =>
            {
                if (!File.Exists(inputPath))
                {
                    throw new FileNotFoundException("Файл не найден", inputPath);
                }

                string outputPath = GenerateOutputPath(inputPath, "_trimmed");

                using var reader = new AudioFileReader(inputPath);

                if (startSeconds < 0) startSeconds = 0;
                if (endSeconds > reader.TotalTime.TotalSeconds)
                    endSeconds = reader.TotalTime.TotalSeconds;

                var startOffset = TimeSpan.FromSeconds(startSeconds);
                var endOffset = TimeSpan.FromSeconds(endSeconds);

                var trimmed = new OffsetSampleProvider(reader)
                {
                    SkipOver = startOffset,
                    Take = endOffset - startOffset
                };

                WaveFileWriter.CreateWaveFile16(outputPath, (ISampleProvider)trimmed.ToWaveProvider16());
                return outputPath;
            });
        }

        public async Task<string> ConcatenateAudioAsync(IEnumerable<string> filePaths)
        {
            return await Task.Run(() =>
            {
                var fileList = filePaths.ToList();
                if (!fileList.Any())
                {
                    throw new ArgumentException("Список файлов пуст");
                }

                string outputPath = Path.Combine(_outputFolder,
                    $"concatenated_{DateTime.Now:yyyyMMdd_HHmmss}.wav");

                var readers = fileList.Select(f => new AudioFileReader(f)).ToList();

                try
                {
                    var concat = new ConcatenatingSampleProvider(readers);
                    WaveFileWriter.CreateWaveFile16(outputPath, (ISampleProvider)concat.ToWaveProvider16());
                    return outputPath;
                }
                finally
                {
                    readers.ForEach(r => r.Dispose());
                }
            });
        }

        public async Task<string> ApplyNoiseReductionAsync(string inputPath)
        {
            return await Task.Run(() =>
            {
                if (!File.Exists(inputPath))
                {
                    throw new FileNotFoundException("Файл не найден", inputPath);
                }

                string outputPath = GenerateOutputPath(inputPath, "_denoised");

                using var reader = new AudioFileReader(inputPath);

                var highPass = new HighPassFilterSampleProvider(reader, 80); // 80 Hz cutoff

                WaveFileWriter.CreateWaveFile16(outputPath, (ISampleProvider)highPass.ToWaveProvider16());
                return outputPath;
            });
        }

        public async Task<string> NormalizeVolumeAsync(string inputPath)
        {
            return await Task.Run(() =>
            {
                if (!File.Exists(inputPath))
                {
                    throw new FileNotFoundException("Файл не найден", inputPath);
                }

                string outputPath = GenerateOutputPath(inputPath, "_normalized");

                using var reader = new AudioFileReader(inputPath);

                float max = 0;
                var buffer = new float[reader.WaveFormat.SampleRate];
                int samplesRead;

                while ((samplesRead = reader.Read(buffer, 0, buffer.Length)) > 0)
                {
                    for (int i = 0; i < samplesRead; i++)
                    {
                        var abs = Math.Abs(buffer[i]);
                        if (abs > max) max = abs;
                    }
                }

                float normalizeMultiplier = max > 0 ? 0.95f / max : 1.0f;

                reader.Position = 0;
                var volumeProvider = new VolumeSampleProvider(reader)
                {
                    Volume = normalizeMultiplier
                };

                WaveFileWriter.CreateWaveFile16(outputPath, (ISampleProvider)volumeProvider.ToWaveProvider16());
                return outputPath;
            });
        }

        #endregion

        #region Helper Methods

        private string GenerateOutputPath(string inputPath, string suffix)
        {
            string directory = Path.GetDirectoryName(inputPath);
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string extension = Path.GetExtension(inputPath);

            return Path.Combine(directory, $"{fileNameWithoutExt}{suffix}{extension}");
        }

        #endregion
    }

    #region Helper Classes

    internal class HighPassFilterSampleProvider : ISampleProvider
    {
        private readonly ISampleProvider source;
        private readonly float cutoffFrequency;
        private float lastSample;

        public HighPassFilterSampleProvider(ISampleProvider source, float cutoffFrequency)
        {
            this.source = source;
            this.cutoffFrequency = cutoffFrequency;
            WaveFormat = source.WaveFormat;
        }

        public WaveFormat WaveFormat { get; }

        public int Read(float[] buffer, int offset, int count)
        {
            int samplesRead = source.Read(buffer, offset, count);

            float rc = 1.0f / (cutoffFrequency * 2 * (float)Math.PI);
            float dt = 1.0f / WaveFormat.SampleRate;
            float alpha = rc / (rc + dt);

            for (int i = 0; i < samplesRead; i++)
            {
                float currentSample = buffer[offset + i];
                buffer[offset + i] = alpha * (lastSample + currentSample - lastSample);
                lastSample = currentSample;
            }

            return samplesRead;
        }
    }

    #endregion
}