using StackExchange.Redis;
using TaskJobsApi.Models;

namespace TaskJobsApi.Services
{
    public class RedisJobQueue : IJobQueue
    {
        private readonly IDatabase _db;
        private const string QUEUE_KEY = "jobs:queue"; // Redis list

        public RedisJobQueue(IConnectionMultiplexer mux) { _db = mux.GetDatabase(); }

        public ValueTask QueueAsync(Job job, CancellationToken ct = default)
        {
            _db.ListRightPush(QUEUE_KEY, job.Id.ToString());
            return ValueTask.CompletedTask;
        }

        public async IAsyncEnumerable<Job> DequeueAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                // Non-blocking pop + backoff
                var res = await _db.ListLeftPopAsync(QUEUE_KEY);
                if (res.HasValue)
                {
                    if (Guid.TryParse(res.ToString(), out var id))
                        yield return new Job { Id = id }; // shell; JobProcessor ще зареди целия job
                    continue;
                }
                await Task.Delay(400, ct);
            }
        }
    }
}
