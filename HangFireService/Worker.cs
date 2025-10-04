using Hangfire;

namespace HangFireService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);

            // Fire-and-Forget job
            BackgroundJob.Enqueue<JobService>(job => job.SendEmail("user@example.com", "Welcome Email"));

            // Delayed job
            BackgroundJob.Schedule<JobService>(job => job.GenerateReport(), TimeSpan.FromMinutes(1));

            // Recurring job
            RecurringJob.AddOrUpdate<JobService>(job => job.GenerateReport(), Cron.Daily);

            RecurringJob.AddOrUpdate<JobService>(job => job.AddData(), Cron.Minutely);

            return Task.CompletedTask;
        }
    }
}
