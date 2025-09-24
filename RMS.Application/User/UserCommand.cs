using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;   // <-- this is required
using MediatR;
using RMS.Domain.Entities;
 

namespace RMS.Application.User
{
    #region Create User
    public record CreateUserCommand( 
          Guid Id,string Username,string Email, int? Status, DateTime? CreatedAt,Guid? CreatedBy,DateTime? ModifyAt,Guid? ModifyBy,Guid compId) : IRequest<Guid>;


    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .MaximumLength(50);
            RuleFor(x => x.compId)
               .NotEmpty();
          


            RuleFor(x => x.Email)
                .NotEmpty()
                .MaximumLength(200);
        }
    }

    #endregion
    #region Get Select All User
    public record GetAllUserQuery( Guid compId) : IRequest<List<UserDto>>;
    public class GetAllUserQueryValidator : AbstractValidator<GetAllUserQuery>
    {
        public GetAllUserQueryValidator()
        { 
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Select User By Id
    public record GetUserByIdQuery(Guid Id, Guid compId) : IRequest<UserDto>;

    public class GetJobByIdQueryValidator : AbstractValidator<GetUserByIdQuery>
    {
        public GetJobByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Delete user 
    public record DeleteuserCommand(Guid Id, Guid DoneBy, Guid compId) : IRequest;
    public class DeleteuserCommandValidator : AbstractValidator<DeleteuserCommand>
    {
        public DeleteuserCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
        }

    }
    #endregion
    #region Update user Command
    public record UpdateuserCommand(
       Guid Id,
       string UserName,
       string Email, 
       int? Status,
       DateTime? Modifyat,    // ✅ no need for CreatedAt/CreatedBy here
       Guid? ModifyBy,Guid compId
    ) : IRequest;

    public class UpdateuserCommandValidator : AbstractValidator<UpdateuserCommand>
    {
        public UpdateuserCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.UserName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Email).NotEmpty().MaximumLength(200);
        }
    }
    #endregion




}
