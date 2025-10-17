using TaskJobsApi.Models;

namespace TaskJobsApi.DTOs
{
    public record JobDto(Guid Id, JobType Type, JobStatus Status, DateTimeOffset CreatedAt, DateTimeOffset? StartedAt, DateTimeOffset? CompletedAt, string? ResultMessage, string? ResultFilePath);
}
