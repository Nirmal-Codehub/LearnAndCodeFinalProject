namespace PRM.Domain.Entities;

public class SystemConfiguration : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedById { get; set; }

    public User? UpdatedBy { get; set; }
}
