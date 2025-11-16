using System;
using System.Threading.Tasks;

namespace ScreenRecorder.Models
{
    public interface IUpdateChecker
    {
        void GoToDownloadsPage();

        Task<Version> Check();

        string BuildName { get; }
    }
}
