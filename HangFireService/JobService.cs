using HangFireService.Data;
using HangFireService.Models;
    using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HangFireService
{
    public class JobService
    {
        private readonly ILogger<JobService> _logger;

        public JobService(ILogger<JobService> logger)
        {
            _logger = logger;
        }

        public void SendEmail(string to, string subject)
        {
            _logger.LogInformation("Sending email to {to} with subject {subject} at {time}",
                to, subject, DateTimeOffset.Now);
            // Real email sending logic here
        }


        public void AddData()
        {
            _logger.LogInformation("Adding employee at {time}", DateTimeOffset.Now);
            var model = new Employee
            {
                FirstName = "Karan",
                LastName = "Kumar",
                Address = "Delhi",
                Salary = 50000
            };

            using (var context = new EmployeeDbContext())
            {
                context.Employees.Add(model);   
                context.SaveChanges();           
            }
        }


        public void GenerateReport()
        {
            _logger.LogInformation("Report generated at {time}", DateTimeOffset.Now);
            // Report generation logic
        }
    }

}
