using MediatR;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.Notes;
using RMS.Application.Offers;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RMS.Api.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]
    public class OffersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public OffersController(IMediator mediator) => _mediator = mediator;

        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateOffersCommand command)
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

        [HttpGet("AllOffer")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Offers.OffersDto>>> AllOffer(Guid compId  )
        {
            if (  compId == null)
                return BadRequest("Invalid request body");
            try
            {  // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetAllOffersQuery(compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
          
        }

        [HttpGet("OfferbyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Offers.OffersDto>>> OfferbyId(Guid id, Guid compId)
        {
            if (id == null && compId==null)
                return BadRequest("Invalid request body");

            try
            { // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new GetOffersByIdQuery(id, compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
           
        }

        [HttpPost("DeleteOffer")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Offers.OffersDto>>> DeleteOffer([FromBody] DeleteOffersCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {   // Send the GetAllJobsQuery to MediatR
                var jobs = await _mediator.Send(new DeleteOffersCommand(command.Id, command.DoneBy, command.compId));
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
         
        }


        [HttpPost("UpdateOffer")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.Offers.OffersDto>>> UpdateOffer([FromBody] UpdateOffersCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {   // Send the GetAllJobsQuery to MediatR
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
