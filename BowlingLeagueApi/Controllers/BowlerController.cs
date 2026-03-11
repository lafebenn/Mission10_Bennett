using BowlingLeagueApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BowlingLeagueApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BowlerController : ControllerBase
    {
        private readonly BowlingLeagueContext _context;

        // Constructor: ASP.NET automatically hands over the database context here
        public BowlerController(BowlingLeagueContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<Bowler> Get()
        {
            // Use .Include() to grab the Team data at the same time as the Bowler data.
            // Then filter it down to just the Marlins and Sharks
            var bowlerData = _context.Bowlers
                .Include(b => b.Team) 
                .Where(b => b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks")
                .ToArray();

            return bowlerData;
        }
    }
}