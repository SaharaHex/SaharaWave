using CommunityToolkit.Mvvm.Input;
using SaharaWave.Models;

namespace SaharaWave.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}