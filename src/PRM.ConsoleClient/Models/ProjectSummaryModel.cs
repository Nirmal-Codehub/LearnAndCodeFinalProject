namespace PRM.ConsoleClient.Models;

public class ProjectSummaryModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ManagerName { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Health { get; set; } = string.Empty;
    public int CompletedStoryPoints { get; set; }
    public int TotalStoryPoints { get; set; }
}
