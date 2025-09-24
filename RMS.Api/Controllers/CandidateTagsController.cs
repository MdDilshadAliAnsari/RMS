using MediatR;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.Candidates;
using RMS.Application.CandidateTags;
using RMS.Domain;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RMS.Api.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]
    public class CandidateTagsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CandidateTagsController(IMediator mediator) => _mediator = mediator;

        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateCandidateTagsCommand command)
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

        [HttpGet("AllCandidateTags")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.CandidateTags.CandidateTagsDto>>> AllCandidateTags(Guid compId)
        {
            
            try
            {  
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAllCandidateTagsQuery(compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
           
        }

        [HttpGet("CandidateTagsbyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.CandidateTags.CandidateTagsDto>>> CandidateTagsbyId(Guid id, Guid compId)
        {
            if (id == null && compId==null)
                return BadRequest("Invalid request body");

            try
            { // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetCandidateTagsByIdQuery(id, compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
           
        }

        [HttpPost("DeleteCandidatesTag")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.CandidateTags.CandidateTagsDto>>> DeleteCandidatesTag([FromBody] DeleteCandidateTagsCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            { // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new DeleteCandidateTagsCommand(command.id, command.CandidateId, command.TagId,command.DoneBy, command.compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
           
        }


        [HttpPost("UpdateCandidatesTag")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.CandidateTags.CandidateTagsDto>>> UpdateCandidatesTag([FromBody] UpdCandidateTagsCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            { // Send the GetAllJobsQuery to MediatR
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
