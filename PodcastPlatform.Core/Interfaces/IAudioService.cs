using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PodcastPlatform.Core.Interfaces
{

    public interface IAudioService
    {
        void StartRecording();
        string StopRecording();
        double GetDurationInSeconds(string filePath);
        Task<string> TrimAudioAsync(string inputPath, double startSeconds, double endSeconds);
        Task<string> ConcatenateAudioAsync(IEnumerable<string> filePaths);
        Task<string> ApplyNoiseReductionAsync(string inputPath);
        Task<string> NormalizeVolumeAsync(string inputPath);
    }
}
