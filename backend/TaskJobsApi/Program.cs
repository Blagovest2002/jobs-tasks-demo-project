using StackExchange.Redis;
using TaskJobsApi.Services;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        // по желание: opts.JsonSerializerOptions.PropertyNamingPolicy = null; // ако искаш PascalCase
    });



// CORS за Angular dev
builder.Services.AddCors(options =>
{
    options.AddPolicy("dev", p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

// Redis connection
var redisConn = builder.Configuration.GetSection("Redis").GetValue<string>("Connection")!;
builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConn));

// Swap към Redis имплементации
builder.Services.AddSingleton<ITaskRepository, RedisTaskRepository>();
builder.Services.AddSingleton<IJobStore, RedisJobStore>();
builder.Services.AddSingleton<IJobQueue, RedisJobQueue>();

builder.Services.AddHostedService<JobProcessor>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("dev");
app.MapControllers();

app.Run();
