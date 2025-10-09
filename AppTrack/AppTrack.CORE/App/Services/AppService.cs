using AppTrack.DOMAIN;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.CORE.Services
{
    public class AppService : IAppService
    {
        private readonly IAppRepository appRepository;
        private readonly ICostCenterRepository costCenterRepository;
        private readonly IDatabaseRepository databaseRepository;
        public AppService(IAppRepository appRepository, 
            ICostCenterRepository costCenterRepository, 
            IDatabaseRepository databaseRepository)
        {
            this.appRepository = appRepository;
            this.costCenterRepository = costCenterRepository;
            this.databaseRepository = databaseRepository;
        }

        public async Task<App> DeleteAsync(int id)
        {
            var app = await this.appRepository.Delete(id);
            this.appRepository.SaveChangesAsync();
            return app;
        }

        public IQueryable<App> GetAll()
        {
            return this.appRepository.GetAll();
        }

        public async Task<App> UpsertAsync(App app)
        {
            var dbApp = app.Id != 0
                ? await appRepository
                    .GetAll()
                    .Include(a => a.SupportEmail)
                    .FirstOrDefaultAsync(a => a.Id == app.Id)
                : null;

            if (dbApp == null)
            {
                dbApp = new App
                {
                    Name = app.Name,
                    IdCostCenter = app.IdCostCenter,
                    IdDatabase = app.IdDatabase,
                    SupportEmail = app.SupportEmail
                        .Select(se => new SupportEmail { Email = se.Email })
                        .ToList()
                };

                await appRepository.Insert(dbApp);
            }
            else
            {
                dbApp.Name = app.Name;
                dbApp.IdCostCenter = app.IdCostCenter;
                dbApp.IdDatabase = app.IdDatabase;

                ManageChilds(dbApp.SupportEmail, app.SupportEmail);
            }

            await appRepository.SaveChangesAsync();
            return dbApp;
        }

        /// <summary>
        /// Manages a collection of child entities: adds new ones, removes missing ones, and keeps the existing ones.
        /// </summary>
        private void ManageChilds(ICollection<SupportEmail> existing, ICollection<SupportEmail> incoming)
        {
            incoming ??= new List<SupportEmail>();

            var toRemove = existing
                .Where(se => !incoming.Any(i => string.Equals(i.Email, se.Email, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            foreach (var remove in toRemove)
                existing.Remove(remove);

            var existingEmails = existing.Select(se => se.Email).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var se in incoming)
            {
                if (!existingEmails.Contains(se.Email))
                    existing.Add(new SupportEmail { Email = se.Email });
            }
        }
    }
}
