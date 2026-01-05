using DotnetPgDemo.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotnetPgDemo.Api
{
    [Route("api/[controller]")] // localhost:5000/api/people
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PeopleController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePerson(Person person)
        {
            try
            {
                _context.People.Add(person);
                await _context.SaveChangesAsync();
                // return Ok(person); // 200 status code
                return CreatedAtRoute("GetPersonById",new{ id = person.Id }, person); // 201 Created

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPeople()
        {
            try
            {
                var people = await _context.People.ToListAsync(); 
                return Ok(people); // 200 status
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("{id}", Name = "GetPersonById")]
        public async Task<IActionResult> GetPersonById(int id)
        {
            try
            {
                var person = await _context.People.FindAsync(id); 

                if(person is null)
                {
                    return NotFound($"Person with id: ${id} does not found");
                }

                return Ok(person); // 200 status
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePerson(int id , [FromBody] Person person)
        {
            try
            {
                if (id != person.Id)
                {
                    return BadRequest($"Id in the query and in the body does not match");
                }

                var personExists = _context.People.Any(p=>p.Id==id);

                if (!personExists)
                {
                    return NotFound($"Person with id: ${id} does not exists");
                }

                _context.People.Update(person);
                await _context.SaveChangesAsync();
                return NoContent(); // 204 Empty

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePerson(int id)
        {
            try
            {
                var person = await _context.People.FindAsync(id);

                if (person is null)
                {
                    return NotFound($"Person with id: ${id} does not exists");
                }

                _context.People.Remove(person);
                await _context.SaveChangesAsync();
                return NoContent(); // 204 Empty

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
