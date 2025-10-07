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
    }
}
