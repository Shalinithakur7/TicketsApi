using Microsoft.AspNetCore.Mvc;
using TicketsAPI.Models;

namespace TicketsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<Ticket> Get()
        {
            // Updated Static data focusing on features, requests, and tasks
            return new List<Ticket>
            {
                new Ticket
                {
                    Id = 1001,
                    ShortDescription = "Implement Dark Mode Feature",
                    Description = "Add a toggle button in user settings to switch the entire application theme.",
                    CreatedDate = new DateTime(2025, 10, 20),
                    Severity = "High",
                    TargetDate = new DateTime(2025, 10, 25),
                    Status = "In Progress"
                },
                new Ticket
                {
                    Id = 1002,
                    ShortDescription = "Update FAQ Section",
                    Description = "Review and update the Frequently Asked Questions (FAQ) section.",
                    CreatedDate = new DateTime(2025, 11, 05),
                    Severity = "Low",
                    TargetDate = new DateTime(2025, 12, 15),
                    Status = "Open"
                },
                new Ticket
                {
                    Id = 1003,
                    ShortDescription = "Database Backup Optimization",
                    Description = "Implement compression and incremental backup strategy.",
                    CreatedDate = new DateTime(2025, 11, 28),
                    Severity = "Medium",
                    TargetDate = new DateTime(2025, 12, 05),
                    Status = "Closed"
                }
            };
        }
    }
}