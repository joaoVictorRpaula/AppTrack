using AppTrack.DOMAIN;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace AppTrack.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatabaseController : ODataController
    {
        private readonly IDatabaseService databaseService;
        public DatabaseController(IDatabaseService service)
        {
            this.databaseService = service;
        }

        [HttpGet]
        [EnableQuery]
        public IQueryable<Database> Get()
        {
            return this.databaseService.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Database database)
        {
            return Ok(await this.databaseService.InsertAsync(database));
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Database database)
        {
            return Ok(await this.databaseService.UpdateAsync(database));
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id)
        {
            try
            {
                var result = await this.databaseService.DeleteAsync(id);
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
            var database = this.databaseService.GetById(id);

            if (database == null)
            {
                return NotFound();
            }

            return Ok(database);
        }
    }
}
