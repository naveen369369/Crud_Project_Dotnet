using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web_API.Data;
using Web_API.Model;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CountryController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public ActionResult<Country> CreateCountry([FromBody] Country country, string str)
        {
            if (str.ToLower() == "naveen")
            {
                try
                {
                    _context.Countries.Add(country);
                    _context.SaveChanges();
                    return CreatedAtAction("GetCountries", new { ID = country.ID }, country);
                }
                catch (Exception e)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
                }
            }
            else
            {
                return BadRequest("Invalid UserName");
            }
        }
        [HttpGet]
        public ActionResult<IEnumerable<Country>> GetCountries()
        {
            try
            {
                var countries = _context.Countries.ToList();
                return Ok(countries);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
        [HttpGet("{ID:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<Country> GetParticular(int ID)
        {
            try
            {
                var countrie = _context.Countries.Find(ID);
               if (countrie != null)
                    return Ok(countrie);
                else
                {
                    return NoContent();
                }
                
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpPut]
        public ActionResult<Country> Update([FromBody]Country country)
        {
           
            var upcontry = _context.Countries.Update(country);
            _context.SaveChanges();
            return Ok("Updated Successfully");
        }

        [HttpDelete("{ID:int}")]
        public ActionResult Delete(int ID)
        {

            var upcontry = _context.Countries.Find(ID);
            if (upcontry != null)
            {
                _context.Countries.Remove(upcontry);
            }
            else
            {
                return BadRequest("Invalid ID");
            }
            _context.SaveChanges();
            return BadRequest("not modified to delted");
        }
    }
}
