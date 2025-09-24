using MediatR;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.Applications;
using RMS.Application.company;

namespace RMS.Api.Controllers
{  
    [ApiController]
    [Route("api/[controller]")]
    public class companyController : ControllerBase
    {
        private readonly IMediator _mediator;
        public companyController(IMediator mediator) => _mediator = mediator;

        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreatecompanyCommand command)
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
                return StatusCode(500, "An error occurred while creating the Company");
            }
        }

        [HttpGet("Allcompany")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.company.CompanyDto>>> Allcompany()
        {
          
            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAllcompanyQuery());
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the Company");
            }

        }

        [HttpGet("companybyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.company.CompanyDto>>> companybyId(Guid id)
        {
            if (id == null )
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetcompanyByIdQuery(id));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the Company");
            }

        }

        [HttpPost("Deletecompany")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.company.CompanyDto>>> Deletecompany([FromBody] DeletecompanyCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new DeletecompanyCommand(command.Id, command.DoneBy));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the Company");
            }

        }


        [HttpPost("Updatecompany")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.company.CompanyDto>>> Updatecompany([FromBody] UpdcompanyCommand command)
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
                return StatusCode(500, "An error occurred while creating the Company");
            }

        }
    }
}
