using AutoMapper;
using KarmaWatchFinalApp.Data;
using KarmaWatchFinalApp.Helpers.Extensions;
using KarmaWatchFinalApp.Models;
using KarmaWatchFinalApp.Services.Interfaces;
using KarmaWatchFinalApp.ViewModels.Essence;
using KarmaWatchFinalApp.ViewModels.Team;
using Microsoft.EntityFrameworkCore;

namespace KarmaWatchFinalApp.Services
{
    public class TeamService : ITeamService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public TeamService(AppDbContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task CreateAsync(TeamCreateVM request)
        {
            string fileName = $"{Guid.NewGuid()}-{request.Photo.FileName}";
            string path = _env.GetFilePath("assets/img/about", fileName);

            var data = _mapper.Map<Team>(request);

            data.Image = fileName;

            await _context.Teams.AddAsync(data);
            await _context.SaveChangesAsync();
            await request.Photo.SaveFileAsync(path);
        }

        public async Task DeleteAsync(int id)
        {

            Team team = await _context.Teams.Where(m => m.Id == id).FirstOrDefaultAsync();
            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();

            string path = _env.GetFilePath("assets/img/about", team.Image);

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        public async Task EditAsync(TeamEditVM request)
        {
            string fileName;

            if (request.Photo is not null)
            {
                string oldPath = _env.GetFilePath("assets/img/about", request.Image);
                fileName = $"{Guid.NewGuid()}-{request.Photo.FileName}";
                string newPath = _env.GetFilePath("assets/img/about", fileName);

                if (File.Exists(oldPath))
                {
                    File.Delete(oldPath);
                }

                await request.Photo.SaveFileAsync(newPath);

            }
            else
            {
                fileName = request.Image;
            }

            Team dbTeam = await _context.Teams.FirstOrDefaultAsync(m => m.Id == request.Id);


            _mapper.Map(request, dbTeam);

            dbTeam.Image = fileName;

            _context.Teams.Update(dbTeam);

            await _context.SaveChangesAsync();
        }

        public async Task<List<TeamVM>> GetAllAsync()
        {
            var datas = await _context.Teams.ToListAsync();

            return _mapper.Map<List<TeamVM>>(datas);
        }

        public async Task<TeamVM> GetByIdAsync(int id)
        {
            Team data = await _context.Teams.FirstOrDefaultAsync(m => m.Id == id);
            return _mapper.Map<TeamVM>(data);
        }
    }
}
