using AppTrack.DOMAIN;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace AppTrack.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppController : ODataController
    {
        private readonly IAppService appService;
        public AppController(IAppService service)
        {
            this.appService = service;
        }

        [HttpGet]
        [EnableQuery]
        public IQueryable<App> Get()
        {
            return this.appService.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] App app)
        {
            return Ok(await this.appService.UpsertAsync(app));
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id)
        {
            try
            {
                var result = await this.appService.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public IActionResult GetById(int id)
        {
            var costCenter = this.appService.GetById(id);

            if (costCenter == null)
            {
                return NotFound();
            }

            return Ok(costCenter);
        }
    }
}
