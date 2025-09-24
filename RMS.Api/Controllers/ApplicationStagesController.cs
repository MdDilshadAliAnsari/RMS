using MediatR;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.OTP;
using RMS.Application.ApplicationStages;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RMS.Api.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationStagesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ApplicationStagesController(IMediator mediator) => _mediator = mediator;
        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateAppstageCommand command)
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

        [HttpGet("Allappstage")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.ApplicationStages.ApplicationStagesDto>>> Allapplicationstages(Guid compId)
        {
            if ( compId == null)
                return BadRequest("Invalid request body");
            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAllAppstageQuery(compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
          
        }

        [HttpGet("AppstagebyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.ApplicationStages.ApplicationStagesDto>>> ApplicationstagebyId(Guid id, Guid compId) 
        {
            if (id == null && compId==null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAppstageByIdQuery(id,compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
           
        }

        [HttpPost("Deleteappstage")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.ApplicationStages.ApplicationStagesDto>>> Deleteappstage([FromBody] DeleteAppstageCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new DeleteAppstageCommand(command.Id, command.DoneBy, command.compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }


            
        }


        [HttpPost("Updateappstage")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.ApplicationStages.ApplicationStagesDto>>> Updateappstage([FromBody] UpdAppstageCommand command)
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
