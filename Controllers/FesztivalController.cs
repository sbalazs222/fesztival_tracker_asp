using Microsoft.AspNetCore.Mvc;
using fesztival_tracker.Interfaces;

namespace fesztival_tracker.Controllers
{
    [ApiController]
    [Route("fesztival")]
    public class FesztivalController : ControllerBase
    {
        private readonly IFesztivalRepository _fesztivalRepository;

        public FesztivalController(IFesztivalRepository fesztivalRepository)
        {
            _fesztivalRepository = fesztivalRepository;
        }

        [HttpGet("{bandId}")]
        public async Task<IActionResult> GetFesztivalByBand(string bandId)
        {
            var festivals = await _fesztivalRepository.GetFesztivalByBand(bandId);

            if (festivals == null)
            {
                return NotFound();
            }

            return Ok(festivals);
        }
    }
}
