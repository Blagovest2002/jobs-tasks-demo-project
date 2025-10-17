using Microsoft.AspNetCore.Mvc;
using TaskJobsApi.DTOs;
using TaskJobsApi.Models;
using TaskJobsApi.Services;

namespace TaskJobsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IJobQueue _queue;
        private readonly IJobStore _jobs;

        public JobsController(IJobQueue queue, IJobStore jobs)
        {
            _queue = queue;
            _jobs = jobs;
        }

        // POST /api/jobs
        [HttpPost]
        public async Task<ActionResult<JobDto>> Create([FromBody] CreateJobDto dto, CancellationToken ct)
        {
            var job = new Job { Type = dto.Type, Status = JobStatus.Queued };
            await _jobs.AddAsync(job);
            await _queue.QueueAsync(job, ct);

            return CreatedAtAction(nameof(GetById), new { id = job.Id }, ToDto(job));
        }

        // GET /api/jobs/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<JobDto>> GetById(Guid id)
        {
            var job = await _jobs.GetAsync(id);
            if (job is null) return NotFound();
            return Ok(ToDto(job));
        }

        private static JobDto ToDto(Job j) =>
            new(j.Id, j.Type, j.Status, j.CreatedAt, j.StartedAt, j.CompletedAt, j.ResultMessage, j.ResultFilePath);
    }
}
