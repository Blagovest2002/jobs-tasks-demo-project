using System.Text;
using TaskJobsApi.Models;

namespace TaskJobsApi.Services
{
    public class JobProcessor : BackgroundService
    {
        private readonly ILogger<JobProcessor> _logger;
        private readonly IJobQueue _queue;
        private readonly IJobStore _jobs;
        private readonly ITaskRepository _tasks;
        private readonly IWebHostEnvironment _env;

        public JobProcessor(
            ILogger<JobProcessor> logger,
            IJobQueue queue,
            IJobStore jobs,
            ITaskRepository tasks,
            IWebHostEnvironment env)
        {
            _logger = logger;
            _queue = queue;
            _jobs = jobs;
            _tasks = tasks;
            _env = env;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var shell in _queue.DequeueAsync(stoppingToken))
            {
                // RedisJobQueue връща само Id → зареди целия job от IJobStore
                var job = await _jobs.GetAsync(shell.Id);
                if (job is null)
                {
                    _logger.LogWarning("Dequeued job {JobId} not found in store.", shell.Id);
                    continue;
                }

                try
                {
                    job.Status = JobStatus.Running;
                    job.StartedAt = DateTimeOffset.UtcNow;
                    await _jobs.UpdateAsync(job);

                    switch (job.Type)
                    {
                        case JobType.MarkAllDone:
                            {
                                var n = await _tasks.MarkAllDoneAsync();
                                job.ResultMessage = $"Marked {n} tasks as Done.";
                                break;
                            }

                        case JobType.ExportTasksToFile:
                            {
                                var all = await _tasks.GetAllAsync();
                                var sb = new StringBuilder();
                                sb.AppendLine("Id\tTitle\tStatus\tUpdatedAt");
                                foreach (var t in all)
                                    sb.AppendLine($"{t.Id}\t{t.Title}\t{t.Status}\t{t.UpdatedAt:O}");

                                var dir = Path.Combine(_env.ContentRootPath, "exports");
                                Directory.CreateDirectory(dir);
                                var path = Path.Combine(dir, $"tasks_{DateTimeOffset.UtcNow:yyyyMMdd_HHmmss}.txt");
                                await File.WriteAllTextAsync(path, sb.ToString());
                                job.ResultFilePath = path;
                                job.ResultMessage = "Export completed.";
                                break;
                            }
                    }

                    job.Status = JobStatus.Completed;
                    job.CompletedAt = DateTimeOffset.UtcNow;
                    await _jobs.UpdateAsync(job);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Job {JobId} failed", job.Id);
                    job.Status = JobStatus.Failed;
                    job.ResultMessage = ex.Message;
                    job.CompletedAt = DateTimeOffset.UtcNow;
                    await _jobs.UpdateAsync(job);
                }
            }
        }
    }
}
