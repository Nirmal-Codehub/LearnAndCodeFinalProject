namespace PRM.Domain.Exceptions;

public class AllocationConflictException : DomainException
{
    public int CurrentUtilisation { get; }
    public int RequestedUtilisation { get; }

    public AllocationConflictException(int current, int requested)
        : base($"Allocation would exceed 100%. Current: {current}%, Requested: {requested}%, Total: {current + requested}%.")
    {
        CurrentUtilisation = current;
        RequestedUtilisation = requested;
    }
}
