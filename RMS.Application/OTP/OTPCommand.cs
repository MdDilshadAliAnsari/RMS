using FluentValidation;
using MediatR;
using RMS.Application.Offers;
using RMS.Application.Token;
using RMS.Application.User;
using RMS.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.OTP
{
    #region Create OTP
    public record CreateOTPCommand(
            Guid Id,  int? UserType, string? Email, Guid CreatedBy ,Guid compId) : IRequest<USEROTP>;

    
   public class CreateOTPCommandValidator : AbstractValidator<CreateOTPCommand>
    {
        public CreateOTPCommandValidator()
        {
            RuleFor(x => x.UserType)
               .NotEmpty();
            RuleFor(x => x.compId)
             .NotEmpty();
            RuleFor(x => x.Email)
                .NotEmpty(); 
        }
    }

    #endregion
    #region Get Select All OTP
    public record GetAllOTPQuery(Guid compId) : IRequest<List<OTPDto>>;

    public class GetAllOTPQueryValidator : AbstractValidator<GetAllOTPQuery>
    {
        public GetAllOTPQueryValidator()
        {
           
            RuleFor(x => x.compId)
        .NotEmpty();
        }
    }
    #endregion
    #region Select OTP By Id
    public record GetOTPByIdQuery(Guid Id, Guid compId) : IRequest<OTPDto>;

    public class GetOTPByIdQueryValidator : AbstractValidator<GetOTPByIdQuery>
    {
        public GetOTPByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId)
        .NotEmpty();
        }
    }
    #endregion
    #region Delete OTP 
    public record DeleteOTPCommand(Guid Id, Guid DoneBy, Guid compId) : IRequest;
    public class DeleteOTPCommandValidator : AbstractValidator<DeleteOTPCommand>
    {
        public DeleteOTPCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
        }

    }
    #endregion
    #region Update OTP   
    public record UpdOTPCommand(
           Guid Id, int? UserType, string? Email,string OTP, Guid ModifyBy, Guid compId) :   IRequest;


    public class UpdateOTPCommandValidator : AbstractValidator<UpdOTPCommand>
    {
        public UpdateOTPCommandValidator()
        {
       
           
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId)
          .NotEmpty();
            RuleFor(x => x.UserType)
             .NotEmpty();
            RuleFor(x => x.Email)
                .NotEmpty();
            RuleFor(x => x.OTP)
             .NotEmpty();

        }
    }
    #endregion
    #region Get  Re generate OTP for User  
    public record RegenerateOTPCommand(Guid Id, Guid compId) : IRequest<OTPDto>;

    public class RegenerateOTPValidator : AbstractValidator<RegenerateOTPCommand>
    {
        public RegenerateOTPValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Validate OTP   
    public record ValidateOTPCommand(
           Guid Id, int? UserType, string? Email, string OTP, Guid compId) : IRequest<OTPDto>;


    public class ValidateOTPCommandValidator : AbstractValidator<ValidateOTPCommand>
    {
        public ValidateOTPCommandValidator()
        { 
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.UserType)
             .NotEmpty();
            RuleFor(x => x.Email)
                .NotEmpty();
            RuleFor(x => x.OTP)
             .NotEmpty();
            RuleFor(x => x.compId)
           .NotEmpty();

        }
    }
    #endregion
    #region Geting UserID from Email
    public record GetUserIDByEmail(string Email) : IRequest<UserDto>;

    public class GetUserIDByEmailValidator : AbstractValidator<GetUserIDByEmail>
    {
        public GetUserIDByEmailValidator()
        {
            RuleFor(x => x.Email).NotEmpty();

        }
    }
    #endregion
}
