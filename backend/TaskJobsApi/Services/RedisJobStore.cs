using System.Text.Json;
using StackExchange.Redis;
using TaskJobsApi.Models;

namespace TaskJobsApi.Services
{
    public class RedisJobStore : IJobStore
    {
        private readonly IDatabase _db;
        private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);
        private const string JOB_IDS = "jobs:ids";
        private static string JobKey(Guid id) => $"job:{id}";

        public RedisJobStore(IConnectionMultiplexer mux) { _db = mux.GetDatabase(); }

        public async Task<Job> AddAsync(Job job)
        {
            var json = JsonSerializer.Serialize(job, _json);
            await _db.StringSetAsync(JobKey(job.Id), json);
            await _db.SetAddAsync(JOB_IDS, job.Id.ToString());
            return job;
        }

        public async Task<Job?> GetAsync(Guid id)
        {
            var json = await _db.StringGetAsync(JobKey(id));
            return json.HasValue ? JsonSerializer.Deserialize<Job>(json!, _json) : null;
        }

        public Task UpdateAsync(Job job)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(job, _json);
            return _db.StringSetAsync(JobKey(job.Id), json);
        }
    }
}
