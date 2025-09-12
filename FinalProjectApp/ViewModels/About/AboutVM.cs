using FinalProjectApp.Models;
using FinalProjectApp.ViewModels.BestWorker;
using FinalProjectApp.ViewModels.Parmufer;
using FinalProjectApp.ViewModels.Team;

namespace FinalProjectApp.ViewModels.About
{
    public class AboutVM
    {
        public ParfumerVM Parfumer { get; set; }
        public List<TeamVM> Teams { get; set; }
        public BestWorkerVM Best { get; set; }
    }
}
