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
            await this.appRepository.SaveChangesAsync();
            return app;
        }

        public IQueryable<App> GetAll()
        {
            return this.appRepository.GetAll();
        }

        public async Task<App> UpsertAsync(App app)
        {
            var costCenterDb = costCenterRepository
                .GetAll()
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == app.IdCostCenter);

            if (costCenterDb == null)
            {
                throw new Exception("Invalid CostCenter");
            }

            var databaseDb = databaseRepository
                .GetAll()
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == app.IdDatabase);

            if (databaseDb == null)
            {
                throw new Exception("Invalid Database");
            }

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
                    Code = app.Code,
                    InstallationLocation = app.InstallationLocation,
                    IdCostCenter = app.IdCostCenter,
                    IdDatabase = app.IdDatabase,
                    Status = app.Status,
                    SupportEmail = app.SupportEmail
                };

                await appRepository.Insert(dbApp);
            }
            else
            {
                dbApp.Name = app.Name;
                dbApp.Code = app.Code;
                dbApp.InstallationLocation = app.InstallationLocation;
                dbApp.Status = app.Status;
                dbApp.IdCostCenter = app.IdCostCenter;
                dbApp.IdDatabase = app.IdDatabase;

                ManageChilds(dbApp.SupportEmail, app.SupportEmail);
            }

            await appRepository.SaveChangesAsync();
            return dbApp;
        }
        public App GetById(int id)
        {
            return this.appRepository.GetById(id);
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
