using Microsoft.AspNetCore.Mvc;
using Web_API.Data;
using Web_API.Model;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetailsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public ActionResult<DetailsDto> CreateCountry ([FromBody] DetailsDto details)
        {
            try
            {
                _context.Details.Add(details);

                _context.SaveChanges();

                return Ok(details);
            }
            catch (Exception e)
            {
                return StatusCode
                (
                    StatusCodes.Status500InternalServerError,
                    e.InnerException?.Message ?? e.Message
                );
            }
        }
    }
}