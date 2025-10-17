using TaskJobsApi.Models;

namespace TaskJobsApi.Services
{
    public interface IJobStore
    {
        Task<Job> AddAsync(Job job);
        Task<Job?> GetAsync(Guid id);
        Task UpdateAsync(Job job);
    }
}
