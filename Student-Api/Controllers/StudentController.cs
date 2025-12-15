using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Student_Api.Services;

namespace Student_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _studentService;
        public StudentController(StudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet()]
        public async Task<IActionResult> Gets()
        {
            try
            {
                return Ok(await this._studentService.GetsAsNoTracking());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,);
            }
        }
        [HttpGet("{Id:guid")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            try
            {
                if (Guid.Empty == Id)
                {
                    return BadRequest();
                }
                return Ok(await this._studentService.GetByIdAsNoTracking(Id));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
