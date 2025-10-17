using System.Text.Json;
using StackExchange.Redis;
using TaskJobsApi.Models;

namespace TaskJobsApi.Services
{
    public class RedisTaskRepository : ITaskRepository
    {
        private readonly IDatabase _db;
        private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);
        private const string TASK_IDS = "tasks:ids"; // set of GUIDs
        private static string TaskKey(Guid id) => $"task:{id}";

        public RedisTaskRepository(IConnectionMultiplexer mux) { _db = mux.GetDatabase(); }

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            task.Id = Guid.NewGuid();
            task.CreatedAt = DateTimeOffset.UtcNow;
            task.UpdatedAt = task.CreatedAt;
            var json = JsonSerializer.Serialize(task, _json);
            await _db.StringSetAsync(TaskKey(task.Id), json);
            await _db.SetAddAsync(TASK_IDS, task.Id.ToString());
            return task;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            await _db.KeyDeleteAsync(TaskKey(id));
            await _db.SetRemoveAsync(TASK_IDS, id.ToString());
            return true;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            var ids = (await _db.SetMembersAsync(TASK_IDS)).Select(v => Guid.Parse(v!));
            var list = new List<TaskItem>();
            foreach (var id in ids)
            {
                var json = await _db.StringGetAsync(TaskKey(id));
                if (!json.HasValue) continue;
                var item = JsonSerializer.Deserialize<TaskItem>(json!, _json);
                if (item is not null) list.Add(item);
            }
            return list.OrderByDescending(x => x.UpdatedAt);
        }

        public async Task<TaskItem?> GetAsync(Guid id)
        {
            var json = await _db.StringGetAsync(TaskKey(id));
            return json.HasValue ? JsonSerializer.Deserialize<TaskItem>(json!, _json) : null;
        }

        public async Task<bool> UpdateAsync(TaskItem task)
        {
            if (!await _db.KeyExistsAsync(TaskKey(task.Id))) return false;
            task.UpdatedAt = DateTimeOffset.UtcNow;
            var json = JsonSerializer.Serialize(task, _json);
            return await _db.StringSetAsync(TaskKey(task.Id), json);
        }

        public async Task<int> MarkAllDoneAsync()
        {
            var ids = (await _db.SetMembersAsync(TASK_IDS)).Select(v => Guid.Parse(v!));
            int changed = 0;
            foreach (var id in ids)
            {
                var json = await _db.StringGetAsync(TaskKey(id));
                if (!json.HasValue) continue;
                var item = JsonSerializer.Deserialize<TaskItem>(json!, _json)!;
                if (item.Status != Models.TaskStatus.Done)
                {
                    item.Status = Models.TaskStatus.Done;
                    item.UpdatedAt = DateTimeOffset.UtcNow;
                    await _db.StringSetAsync(TaskKey(id), JsonSerializer.Serialize(item, _json));
                    changed++;
                }
            }
            return changed;
        }
    }
}
