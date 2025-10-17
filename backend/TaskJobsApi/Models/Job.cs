namespace TaskJobsApi.Models
{
    public class Job
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public JobType Type { get; set; }
        public JobStatus Status { get; set; } = JobStatus.Queued;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? StartedAt { get; set; }
        public DateTimeOffset? CompletedAt { get; set; }
        public string? ResultMessage { get; set; }
        public string? ResultFilePath { get; set; }
    }
}
