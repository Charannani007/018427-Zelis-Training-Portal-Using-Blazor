using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechnologyLibrary.Models;
using TechnologyLibrary.Repos;

namespace TechnologyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TechnologyController : ControllerBase
    {
        ITechnologyRepo technologyRepo;
        public TechnologyController(ITechnologyRepo repo)
        {
            technologyRepo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            List<Technology> technologies = await technologyRepo.GetAllTechnologiesAsync();
            return Ok(technologies);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                Technology technology = await technologyRepo.GetTechnologyAsync(id);
                return Ok(technology);
            }
            catch (TechnologyException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("Bylevel/{level}")]
        public async Task<IActionResult> GetByLevel(string level)
        {
            try
            {
                List<Technology> technologies = await technologyRepo.GetTechnologiesByLevelAsync(level);
                return Ok(technologies);
            }
            catch (TechnologyException ex)
            {
                return NotFound(ex.Message);
            }
        }


        [HttpPost("{token}")]
        public async Task<IActionResult> Post(string token,Technology technology)
        {
            try
            {
                await technologyRepo.NewTechnologyAsync(technology);
                HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5170/trainingSvc/") };
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                await client.PostAsJsonAsync("Technology", new { technology.TechnologyId });
                return Created($"/api/technology/{technology.TechnologyId}", technology);
            }
            catch (TechnologyException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Technology technology)
        {
            try
            {
                await technologyRepo.UpdateTechnologyAsync(id, technology);
                return Ok(technology);
            }
            catch (TechnologyException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await technologyRepo.DeleteTechnologyAsync(id);
                return Ok("Deleted Successfully");
            }
            catch (TechnologyException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
