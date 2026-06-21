using Formula1.Core.Models;

namespace Formula1.Web.ViewModels;

public class HomeViewModel
{
    public int CurrentDrivers { get; set; }
    public int CurrentTeams { get; set; }
    public int CurrentCircuits { get; set; }
    public IReadOnlyList<Driver> FeaturedDrivers { get; set; } = [];
    public IReadOnlyList<Circuit> FeaturedCircuits { get; set; } = [];
    public IReadOnlyList<HistoricalEvent> LatestHistory { get; set; } = [];
}
