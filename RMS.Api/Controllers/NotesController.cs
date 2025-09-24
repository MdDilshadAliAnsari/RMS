using MediatR;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.CandidateTags;
using RMS.Application.Notes;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RMS.Api.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public NotesController(IMediator mediator) => _mediator = mediator;

        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateNotesCommand command)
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

        [HttpGet("AllNotes")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Notes.NotesDto>>> AllNotes(Guid compId)
        {
            if (compId == null)
                return BadRequest("Invalid request body");
            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAllNotesQuery(compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
            
        }

        [HttpGet("NotesbyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Notes.NotesDto>>> NotesbyId(Guid id , Guid compId)
        {
            if (id == null && compId == null)
                return BadRequest("Invalid request body");

            try
            {  // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetNotesByIdQuery(id, compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
          
        }

        [HttpPost("DeleteNotes")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Notes.NotesDto>>> DeleteNotes([FromBody] DeleteNotesCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {   // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new DeleteNotesCommand(command.Id, command.DoneBy, command.compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
         
        }


        [HttpPost("UpdateNotes")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Notes.NotesDto>>> UpdateNotes([FromBody] UpdateNotesCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {// Send the GetAllJobsQuery to MediatR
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
