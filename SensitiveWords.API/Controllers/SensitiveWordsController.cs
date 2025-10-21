using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SensitiveWords.API.Services;
using SensitiveWords.Shared;
using SensitiveWords.Shared.Models;
using SensitiveWords.Shared.Requests;

namespace SensitiveWords.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SensitiveWordsController : ControllerBase
    {
        private readonly ISensitiveWordService _wordService;
        private readonly ILogger<SensitiveWordsController> _logger;

        public SensitiveWordsController(ISensitiveWordService wordService, ILogger<SensitiveWordsController> logger)
        {
            _wordService = wordService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SensitiveWordDto>), 200)]
        public async Task<ActionResult<IEnumerable<SensitiveWordDto>>> GetAllWords()
        {
            var list = await _wordService.GetAllWordsAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SensitiveWordDto), 200)]
        public async Task<ActionResult<SensitiveWordDto>> GetWord(int id)
        {
            var word = await _wordService.GetWordByIdAsync(id);
            if (word == null) return NotFound();
            return Ok(word);
        }

        [HttpPost]
        [ProducesResponseType(typeof(SensitiveWordDto), 201)]
        public async Task<IActionResult> CreateWord([FromBody] SensitiveWordDto request)
        {
            try
            {
                var created = await _wordService.CreateWordAsync(request);
                return CreatedAtAction(nameof(GetWord), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating sensitive word");
                return StatusCode(500, "An error occurred while creating the word");
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(SensitiveWordDto), 200)]
        public async Task<IActionResult> UpdateWord(int id, [FromBody] SensitiveWordDto request)
        {
            try
            {
                await _wordService.UpdateWordAsync(id, request);
                return NoContent();
             
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sensitive word with ID {WordId}", id);
                return StatusCode(500, "An error occurred while updating the word");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWord(int id)
        {
            await _wordService.DeleteWordAsync(id);
            return NoContent();
        }

        [HttpPost("sanitize")]
        [ProducesResponseType(typeof(SensitiveWordDto), 201)]
        public async Task<IActionResult> Sanitize([FromBody] SanitizeRequest req) // Business logic endpoint — external consumption
        {
            if (req == null) return BadRequest("Request body required");
            var result = await _wordService.SanitizeWordAsync(req);
            return Ok(result);
        }

        //[HttpPost("reload")]
        //[ProducesResponseType(typeof(SensitiveWordDto), 201)]
        //public async Task<IActionResult> Reload() // for admin
        //{
        //    await _wordService.ReloadAsync();
        //    return Ok();
        //}
    }
}
