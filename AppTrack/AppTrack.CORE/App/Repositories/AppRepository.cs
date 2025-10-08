using AppTrack.CORE.DataAccess;
using AppTrack.DOMAIN;
using AppTrack.INFRA.Base.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.CORE.Repositories
{
    public class AppRepository(AppTrackDbContext context) : BaseRepository<App, AppTrackDbContext>(context), IAppRepository
    {
    }
}
