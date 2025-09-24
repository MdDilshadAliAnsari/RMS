using MediatR;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.OTP;
using RMS.Application.Token;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RMS.Api.Controllers
{ 

    [ApiController]
    [Route("api/[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TokenController(IMediator mediator) => _mediator = mediator;

        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateTokenCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
        }

        [HttpGet("Alltoken")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Token.TokenDTO>>> Allapplication(Guid compId)
        {
            if (  compId == null)
                return BadRequest("Invalid request body");


            try
            {
                // Send the GetAllJobsQuery to MediatR
                var Alltoken = await _mediator.Send(new GetAllTokenQuery(compId));
                return Ok(Alltoken);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
       
        }

        [HttpGet("tokenbyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Token.TokenDTO>>> ApplicationbyId(Guid id, Guid compId)
        {
            if (id == null && compId == null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var tokenbyId = await _mediator.Send(new GetTokenByIdQuery(id, compId));
                return Ok(tokenbyId);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
            
        }

        [HttpPost("Deletetoken")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Token.TokenDTO>>> Deleteapp([FromBody] DeleteTokenCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var Deletetoken = await _mediator.Send(new DeleteTokenCommand(command.Id, command.DoneBy, command.compId));
                return Ok(Deletetoken);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
           
        }


        [HttpPost("Updatetoken")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Token.TokenDTO>>> Updateapp([FromBody] UpdateTokenCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {// Send the GetAllJobsQuery to MediatR
                var Updatetoken = await _mediator.Send(command);
                return Ok(Updatetoken);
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
