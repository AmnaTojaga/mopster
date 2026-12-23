namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Status of a job.
/// </summary>
public enum JobStatusType
{
    Assigned = 1,
    InProgress = 2,
    Completed = 3
}