using AppTrack.DOMAIN;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace AppTrack.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CostCenterController : ODataController
    {
        private readonly ICostCenterService costCenterService;
        public CostCenterController(ICostCenterService service)
        {
            this.costCenterService = service;
        }

        [HttpGet]
        [EnableQuery]
        public IQueryable<CostCenter> Get()
        {
            return this.costCenterService.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CostCenter costCenter)
        {
            return Ok(await this.costCenterService.InsertAsync(costCenter));
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] CostCenter costCenter)
        {
            return Ok(await this.costCenterService.UpdateAsync(costCenter));
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id)
        {
            try
            {
                var result = await this.costCenterService.DeleteAsync(id);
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
            var costCenter = this.costCenterService.GetById(id);

            if (costCenter == null)
            {
                return NotFound();
            }

            return Ok(costCenter);
        }
    }
}
