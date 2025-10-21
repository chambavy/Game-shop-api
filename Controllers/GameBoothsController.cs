using GameShop_Api.Models;
using GameShop_Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace GameShop_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameBoothsController : ControllerBase
    {
        private readonly BoothRepository _repository;

        public GameBoothsController(BoothRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetBooths()
        {
            var booths = await _repository.GetAllAsync();
            return Ok(booths);
        }

        [HttpPost]
        public async Task<IActionResult> AddBooth([FromBody] Booth booth)
        {
            // No session info here, just booth data
            booth.IsRunning = false;
            booth.CurrentSessionId = null;

            var created = await _repository.AddAsync(booth);
            return CreatedAtAction(nameof(GetBooths), new { id = created.Id }, created);
        }

        [HttpPost("{id}/start")]
        public async Task<IActionResult> StartSession(int id, [FromBody] Session session)
        {
            var booth = await _repository.GetByIdAsync(id);
            if (booth == null) return NotFound("Booth not found");
            if (booth.IsRunning) return BadRequest("Booth is already running");

            // Create a new session
            var newSession = await _repository.AddSessionAsync(session);

            booth.CurrentSessionId = newSession.Id;
            booth.IsRunning = true;
            await _repository.UpdateAsync(booth);

            return Ok(new
            {
                Message = $"Session started for {booth.BoothName}",
                Session = newSession
            });
        }

        [HttpPost("{id}/stop")]
        public async Task<IActionResult> StopSession(int id)
        {
            var booth = await _repository.GetByIdAsync(id);
            if (booth == null) return NotFound("Booth not found");
            if (!booth.IsRunning) return BadRequest("Booth is not running");

            var session = booth.CurrentSession;
            if (session == null) return BadRequest("No active session linked");

            // Calculate total payment
            var totalHours = session.Hours;
            var totalAmount = totalHours * booth.PricePerHour;

            // Reset booth
            booth.IsRunning = false;
            booth.CurrentSessionId = null;
            await _repository.UpdateAsync(booth);

            return Ok(new
            {
                Message = $"Session ended for {booth.BoothName}",
                Customer = session.CustomerName,
                TotalHours = totalHours,
                AmountToPay = totalAmount
            });
        }
    }
}
