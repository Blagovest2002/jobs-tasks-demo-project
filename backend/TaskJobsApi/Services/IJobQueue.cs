using TaskJobsApi.Models;

namespace TaskJobsApi.Services
{
    public interface IJobQueue
    {
        ValueTask QueueAsync(Job job, CancellationToken ct = default);
        IAsyncEnumerable<Job> DequeueAsync(CancellationToken ct);
    }
}
