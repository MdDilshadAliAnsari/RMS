using MediatR;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.AuditLogs;
using RMS.Application.Candidates;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RMS.Api.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CandidatesController(IMediator mediator) => _mediator = mediator;

        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateCandidatesCommand command)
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

        [HttpGet("AllCandidates")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Candidates.CandidatesDto>>> AllCandidates(Guid compId)
        {

            if (  compId == null)
                return BadRequest("Invalid request body");
            try
            {// Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAllCandidatesQuery(compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
            
        }

        [HttpGet("CandidatesbyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Candidates.CandidatesDto>>> CandidatesbyId(Guid id, Guid compId)
        {
            if (id == null && compId==null)
                return BadRequest("Invalid request body");

            try
            { // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetCandidatesByIdQuery(id, compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
           
        }

        [HttpPost("DeleteCandidates")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Candidates.CandidatesDto>>> DeleteCandidates([FromBody] DeleteCandidatesCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {// Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new DeleteCandidatesCommand(command.Id, command.DoneBy, command.compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
            
        }


        [HttpPost("UpdateCandidates")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Candidates.CandidatesDto>>> UpdateCandidates([FromBody] UpdCandidatesCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {            // Send the GetAllJobsQuery to MediatR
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
