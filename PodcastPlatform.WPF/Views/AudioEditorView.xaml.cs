using PodcastPlatform.WPF.ViewModels;
using System.Windows.Controls;

namespace PodcastPlatform.WPF.Views
{
    public partial class AudioEditorView : UserControl
    {
        public AudioEditorView()
        {
            InitializeComponent();

            DataContext = new AudioEditorViewModel();
        }
    }
}