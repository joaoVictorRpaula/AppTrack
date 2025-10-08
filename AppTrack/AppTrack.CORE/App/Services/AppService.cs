using AppTrack.DOMAIN;
using AppTrack.INFRA.Base.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.CORE.Services
{
    public class AppService : BaseService<App, IAppRepository>, IAppService
    {
        private readonly IAppRepository appRepository;
        public AppService(IAppRepository appRepository) : base(appRepository)
        {
            this.appRepository = appRepository;
        }

        ////public override IQueryable<App> GetAll()
        ////{
        ////    var appsMock = new List<App>
        ////    {
        ////        new App
        ////        {
        ////            Id = 1,
        ////            Name = "Sistema de Produção",
        ////            Code = "SP001",
        ////            CostCenter = "ABC112",
        ////            Status = true,
        ////            Database = "SQL Server",
        ////            InstallationLocation = "Servidor Local 1"
        ////        },
        ////        new App
        ////        {
        ////            Id = 2,
        ////            Name = "Controle de Qualidade",
        ////            Code = "CQ002",
        ////            CostCenter = "ABC306",
        ////            Status = true,
        ////            Database = "MySQL",
        ////            InstallationLocation = "Servidor Local 2"
        ////        }
        ////    };

        ////    return appsMock.AsQueryable();
        ////}
    }
}
