using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using RMS.Application.Jobs;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public JobsController(IMediator mediator) => _mediator = mediator;


        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateJobCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            { 
                var jobId = await _mediator.Send(command);
                return Ok(jobId);
                // or CreatedAtAction(nameof(GetById), new { id = jobId }, jobId) if you add a GetById endpoint
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }




        }

        [HttpGet("Alljobs")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<jobDto>>> Alljobs(Guid compId)
        {
            if ( compId == null)
                return BadRequest("Invalid request body");
            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAllJobsQuery(compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }



        }

        [HttpGet("jobsbyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<jobDto>>> jobsbyId(Guid id, Guid compId)
        {

            if (id == null && compId==null)
                return BadRequest("Invalid request body");

            try
            {

                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetJobByIdQuery(id, compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }



        }

        [HttpPost("Deletejobs")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<jobDto>>> Deletejobs([FromBody] DeleteJobCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            { 
                var jobs = await _mediator.Send(new DeleteJobCommand(command.Id, command.DoneBy, command.compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }


           
        }


        [HttpPost("Updatejobs")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<jobDto>>> Updatejobs([FromBody] UpdateJobCommand command)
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
