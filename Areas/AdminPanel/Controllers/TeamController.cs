using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class TeamController : Controller
    {
        private readonly AppDbContext _context;

        public TeamController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<GetTeamVM> teamVMs = await _context.Teams.Where(t => !t.IsDeleded).Select(t => new GetTeamVM(){
                Id=t.Id,
                Name = t.Name,
                Image = t.Image,
                Job = t.job,
            }).ToListAsync();
           
            return View(teamVMs);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTeamVM createTeamVM)
        {
            if (!ModelState.IsValid) return View(createTeamVM);

            Team team = new()
            {
                Image = "",
                Name = createTeamVM.Name,
                job = createTeamVM.Job,
                Description = createTeamVM.Description,

            };
            await _context.Teams.AddAsync(team);
            await _context.SaveChangesAsync();
            
            return View();
        }
    }
}
