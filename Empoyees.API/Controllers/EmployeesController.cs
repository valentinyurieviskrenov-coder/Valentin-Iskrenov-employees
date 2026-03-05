using Employees.Application.Handlers;
using Empoyees.Application.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Empoyees.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly GetLongestWorkingPairHandler _handler;

        public EmployeesController(GetLongestWorkingPairHandler handler)
        {
            _handler = handler;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null)
                return BadRequest("File is required.");

            var query = new GetLongestWorkingPairQuery(file.OpenReadStream());

            var result = await _handler.Handle(query);

            return Ok(result);
        }
    }
}
