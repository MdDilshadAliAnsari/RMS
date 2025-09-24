using Azure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RMS.Application.Applications;
using RMS.Application.OTP;
using RMS.Application.Token;
using RMS.Domain;
using RMS.Domain.Entities;
using RMS.Infrastructure.Authenticate;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
 
namespace RMS.Api.Controllers
{ 

    [ApiController]
    [Route("api/[controller]")]
    public class OTPController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IAuthenticationUserNew _tokenServiceNew;
        private readonly IConfiguration _configuration;
        private readonly TokenController _tokenController;
        public OTPController(IMediator mediator, IAuthenticationUserNew tokenServiceNew, IConfiguration configuration)// => _mediator = mediator;
        {
            _mediator = mediator;
            _tokenServiceNew = tokenServiceNew;
            _configuration = configuration;
        }


        [HttpPost("create")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateOTPCommand command)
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

        [HttpGet("Allotp")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.OTP.OTPDto>>> Allapplication(Guid compId)
        {


            if (compId == null)
                return BadRequest("Invalid request body");

            try
            {  // Send the GetAllJobsQuery to MediatR
                var Allotp = await _mediator.Send(new GetAllOTPQuery(compId));
                return Ok(Allotp);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
          
        }

        [HttpGet("otpbyId")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.OTP.OTPDto>>> ApplicationbyId(Guid id ,Guid compId)
        {


            if (id == null && compId==null)
                return BadRequest("Invalid request body");

            try
            {

                // Send the GetAllJobsQuery to MediatR
                var otpbyId = await _mediator.Send(new GetOTPByIdQuery(id, compId));
                return Ok(otpbyId);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }

        }

        [HttpPost("Deleteotp")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.OTP.OTPDto>>> Deleteapp([FromBody] DeleteOTPCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var Deleteotp = await _mediator.Send(new DeleteOTPCommand(command.Id, command.DoneBy, command.compId));
                return Ok(Deleteotp);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }

        
        }


        [HttpPost("Updateotp")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.OTP.OTPDto>>> Updateapp([FromBody] UpdOTPCommand command)
        {
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var Updateotp = await _mediator.Send(command);
                return Ok(Updateotp);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
            
        }


        [HttpGet("RegenerateOTP")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.OTP.OTPDto>>> RegenerateOTP(Guid id, Guid compId)
        {

            if (id == null && compId == null)
                return BadRequest("Invalid request body");

            try
            {

                // Send the GetAllJobsQuery to MediatR
                var RegenerateOTP = await _mediator.Send(new RegenerateOTPCommand(id, compId));
                return Ok(RegenerateOTP);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
                return StatusCode(500, "An error occurred while creating the application");
            }
         
        }


        [HttpPost("validateotp")]
        //[Authorize(Roles = "Admin,Recruiter,HiringManager")]
        public async Task<ActionResult<List<RMS.Application.OTP.OTPDto>>> validateotp([FromBody] ValidateOTPCommand command)
        {
            var objresponse="";
            if (command == null)
                return BadRequest("Invalid request body");

            try
            {
                // Send the GetAllJobsQuery to MediatR
                var validateotp = await _mediator.Send(command);
                #region Generate Token
                if (validateotp!=null)
                {
                    var authClaims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Email              , validateotp.Email), 
                            new Claim(JwtRegisteredClaimNames.Jti   , Guid.NewGuid().ToString()),
                            new Claim(ClaimTypes.Role               ,  validateotp.UserType.ToString()) // Assuming ROLENAME is the role's name
                        };

                    var UserDetail = await _mediator.Send(new GetUserIDByEmail(validateotp.Email));

                    int     JwtExpireHour       = Convert.ToInt32(_configuration["JWT:JwtExpireHour"]);
                    string  ValidAudience       = Convert.ToString(_configuration["JWT:ValidAudience"]);
                    string  ValidIssuer         = Convert.ToString(_configuration["JWT:ValidIssuer"]);
                    string  Secret              = Convert.ToString(_configuration["JWT:Secret"]);


                    var token = _tokenServiceNew.CreateTokenNew(authClaims, ValidIssuer, ValidAudience, JwtExpireHour, Secret);
                    // Convert the token into a compact JWT string
                    var tokenHandler = new JwtSecurityTokenHandler();
                    string jwtString = tokenHandler.WriteToken(token);




                    var refreshToken = _tokenServiceNew.GenerateRefreshTokenNew();
                    
                    var cmd = new CreateTokenCommand(
                                                Guid.Empty,                         // Id
                                                UserDetail.Id??Guid.Empty,          // UserId
                                                token.EncodedPayload.ToString(),    // TOKEN
                                                refreshToken.ToString(),            // REFRESHTOKEN
                                                "Bearer",                           // TOKENTYPE
                                                token.IssuedAt,                     // ISSUEDAT
                                                token.ValidTo,                      // EXPIREDAT
                                                0,                                  // ISREVOKED
                                                "1.1.1.1",                          // IPADDRESS
                                                "PostmanRuntime/7.46.1",            // USERAGENT
                                                UserDetail.Id ?? Guid.Empty,         // CreatedBy
                                                command.compId                      // compId
                                            ); 
                    var tokenId = await _mediator.Send(cmd);


                    var response = new
                    {
                        token        = token.EncodedPayload.ToString(),
                        refreshToken = refreshToken.ToString(),
                        expiresInMin = JwtExpireHour,
                        userName    = validateotp.Email,
                        userRole    = (UserType)validateotp.UserType
                    };
                    objresponse = response.ToString();
                } 

                #endregion

               

                return Ok(objresponse);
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
