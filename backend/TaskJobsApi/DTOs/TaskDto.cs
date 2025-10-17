using TaskJobsApi.Models;

namespace TaskJobsApi.DTOs
{
    public record TaskDto(Guid Id, string Title, string? Description, Models.TaskStatus Status, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
}
