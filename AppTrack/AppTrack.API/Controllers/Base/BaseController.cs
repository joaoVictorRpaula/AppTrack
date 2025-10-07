using AppTrack.INFRA.Base.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Web.Http.OData;

namespace AppTrack.API.Controllers.Base
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController<TEntity, TService> : ODataController
        where TEntity : class
        where TService : IBaseService<TEntity>
    {
        protected TService service { get; set; }
        public BaseController(TService service)
        {
            this.service = service;
        }

        [HttpGet]
        [EnableQuery]
        public virtual IQueryable<TEntity> Get()
        {
            return service.GetAll().AsNoTracking();
        }
    }
}
