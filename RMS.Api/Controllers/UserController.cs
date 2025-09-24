using MediatR;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.Jobs;
using RMS.Application.User;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator) => _mediator = mediator;
        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateUserCommand command)
        {

            if (command == null)
                return BadRequest("Invalid request body");

            try
            { 
                var jobId = await _mediator.Send(command);
                return Ok(jobId);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }





        }

        [HttpGet("Allusers")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.User.UserDto>>> Alljobs(Guid compId)
        {
            if (compId == null)
                return BadRequest("Invalid request body");


            try
            {

                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAllUserQuery(compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
             

        }

        [HttpGet("userbyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.User.UserDto>>> jobsbyId(Guid id, Guid compId)
        {
            if (id == null && compId==null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetUserByIdQuery(id, compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }

        
        }

        [HttpPost("Deleteuser")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.User.UserDto>>> Deletejobs([FromBody] DeleteuserCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new DeleteuserCommand(command.Id, command.DoneBy, command.compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }

          
        }


        [HttpPost("Updateuser")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.User.UserDto>>> Updatejobs([FromBody] UpdateuserCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobId = await _mediator.Send(command);
                return Ok(jobId);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }

         
        }
    }
}
