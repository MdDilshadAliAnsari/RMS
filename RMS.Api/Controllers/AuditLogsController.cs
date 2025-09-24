using MediatR;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.ApplicationStages;
using RMS.Application.AuditLogs;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RMS.Api.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AuditLogsController(IMediator mediator) => _mediator = mediator;

        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateAuditLogsCommand command)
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

        [HttpGet("AllAuditLogs")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.AuditLogs.AuditLogsDto>>> AllAuditLogs(Guid compId)
        {
            if (compId == null)
                return BadRequest("Invalid request body");


            try
            {   
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAllAuditLogsQuery(compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
           
        }

        [HttpGet("AuditLogsbyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.AuditLogs.AuditLogsDto>>> AuditLogsbyId(Guid id , Guid compId)
        {
            if (id == null && compId==null)
                return BadRequest("Invalid request body");

            try
            {  // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAuditLogsByIdQuery(id, compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
          
        }

        [HttpPost("DeleteAuditLogs")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.AuditLogs.AuditLogsDto>>> DeleteAuditLogs([FromBody] DeleteAuditLogsCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {  // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new DeleteAuditLogsCommand(command.Id, command.DoneBy, command.compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
          
        }


        [HttpPost("UpdateAuditLogs")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.AuditLogs.AuditLogsDto>>> UpdateAuditLogs([FromBody] UpdAuditLogsCommand command)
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
