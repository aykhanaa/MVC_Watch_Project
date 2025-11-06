using KarmaWatchFinalApp.ViewModels.BestWorker;
using KarmaWatchFinalApp.ViewModels.Reapir;
using KarmaWatchFinalApp.ViewModels.Team;

namespace KarmaWatchFinalApp.ViewModels.About
{
    public class AboutVM
    {
        public RepairVM Repair { get; set; }
        public List<TeamVM> Teams { get; set; }
        public BestWorkerVM Best { get; set; }
    }
}
