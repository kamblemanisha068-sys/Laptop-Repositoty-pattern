using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryLaptop.Models;
using RepositoryLaptop.Repository;

namespace RepositoryLaptop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LaptopController : ControllerBase
    {
        private readonly ILaptop repository;

        public LaptopController(ILaptop repository)
        {
            this.repository = repository;
        }
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var lap = await repository.GetAllAsync();
            return Ok(lap);
        }
        [HttpGet]
        [Route("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var lap = await repository.GetByIdAsync(id);
            if ( lap == null)
            {
                return NotFound();
            }
            return Ok(lap);

        }
        [HttpPost]
        [Route("Add")]
        public async Task<IActionResult> Add(Laptop lap)
        {
            await repository.AddAsync(lap);
            return Ok(lap);
        }
        [HttpPut]
        [Route("Update")]
        public async Task<IActionResult> Update(int id, Laptop lap)
        {
            if( id != lap.LaptopId)
            {
                return BadRequest();
            }
            var updated = await repository.UpdateAsync(id, lap);
            if(updated == null)
            {
                return NotFound();
            }
            return Ok(updated);
        }
        [HttpDelete]
        [Route("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await repository.GetByIdAsync(id);
            if(existing == null)
            {
                return NotFound();
            }
            await repository.DeleteAsync(id);
            return Ok();
        }
    }
}
