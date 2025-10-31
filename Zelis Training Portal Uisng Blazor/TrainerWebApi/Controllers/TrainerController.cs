using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainerLibrary.Models;
using TrainerLibrary.Repos;

namespace TrainerWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TrainerController : ControllerBase
    {
        ITrainerRepo trainerRepo;
        public TrainerController(ITrainerRepo repo)
        {
            trainerRepo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            List<Trainer> trainers = await trainerRepo.GetAllTrainersAsync();
            return Ok(trainers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                Trainer trainer = await trainerRepo.GetTrainerAsync(id);
                return Ok(trainer);
            }
            catch (TrainerException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("Bytype/{type}")]
        public async Task<IActionResult> GetByType(string type)
        {
            try
            {
                List<Trainer> trainers = await trainerRepo.GetTrainersByTypeAsync(type);
                return Ok(trainers);
            }
            catch (TrainerException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("{token}")]
        public async Task<IActionResult> Post(string token,Trainer trainer)
        {
            try
            {
                await trainerRepo.NewTrainerAsync(trainer);
                HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5170/trainingSvc/") };
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                await client.PostAsJsonAsync("Trainer", new { trainer.TrainerId });
                return Created($"/api/trainer/{trainer.TrainerId}", trainer);
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Trainer trainer)
        {
            try
            {
                await trainerRepo.UpdateTrainerAsync(id, trainer);
                return Ok(trainer);
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await trainerRepo.DeleteTrainerAsync(id);
                return Ok("Trainer Deleted");
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
