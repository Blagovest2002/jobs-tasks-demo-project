using TaskJobsApi.Models;

namespace TaskJobsApi.DTOs
{
    public record UpdateTaskDto(string Title, string? Description, Models.TaskStatus Status);
}
