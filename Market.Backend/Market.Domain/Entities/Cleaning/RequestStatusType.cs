namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Status of a cleaning request.
/// </summary>
public enum RequestStatusType
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}