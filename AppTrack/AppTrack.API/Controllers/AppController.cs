using AppTrack.API.Controllers.Base;
using AppTrack.DOMAIN;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppTrack.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppController : BaseController<App, IAppService>
    {
        private readonly IAppService appService;
        public AppController(IAppService service) : base(service)
        {
            this.appService = service;
        }
    }
}
