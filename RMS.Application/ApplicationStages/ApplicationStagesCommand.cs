using FluentValidation;
using MediatR;
using RMS.Application.OTP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.ApplicationStages
{
    #region Create Applications
    public record CreateAppstageCommand(
            Guid Id, Guid ApplicationId, int? StageType, DateTime ScheduledAt, Guid? InterviewerId, string? Feedback, int? Outcome, DateTime CreatedAt, Guid CreatedBy, DateTime ModifyAt, Guid ModifyBy, Guid compId) : IRequest<Guid>;

      
 
    public class CreateAppstageCommandValidator : AbstractValidator<CreateAppstageCommand>
    {
        public CreateAppstageCommandValidator()
        {
            RuleFor(x => x.ApplicationId)
                .NotEmpty();
            RuleFor(x => x.compId)
                .NotEmpty();
            RuleFor(x => x.StageType)
              .NotEmpty();
            RuleFor(x => x.ScheduledAt)
             .NotEmpty();
            RuleFor(x => x.InterviewerId)
          .NotEmpty();

        }
    }

    #endregion
    #region Get Select All Applications
    public record GetAllAppstageQuery(Guid compId) : IRequest<List<ApplicationStagesDto>>;
    public class GetAllAppstageQueryValidator : AbstractValidator<GetAllAppstageQuery>
    {
        public GetAllAppstageQueryValidator()
        {
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Select Applications By Id
    public record GetAppstageByIdQuery(Guid Id, Guid compId) : IRequest<ApplicationStagesDto>;

    public class GetAppstageByIdQueryValidator : AbstractValidator<GetAppstageByIdQuery>
    {
        public GetAppstageByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x. compId).NotEmpty();
        }
    }
    #endregion
    #region Delete Offers 
    public record DeleteAppstageCommand(Guid Id, Guid DoneBy, Guid compId) : IRequest;
    public class DeleteAppstageCommandValidator : AbstractValidator<DeleteAppstageCommand>
    {
        public DeleteAppstageCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
        }

    }
    #endregion
    #region Update Applications   
    public record UpdAppstageCommand(
           Guid Id, Guid ApplicationId, int? StageType, DateTime ScheduledAt, Guid? InterviewerId, string? Feedback, int? Outcome , DateTime ModifyAt, Guid ModifyBy, Guid compId) : IRequest;


    public class UpdateAppstageCommandValidator : AbstractValidator<UpdAppstageCommand>
    {
        public UpdateAppstageCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.ApplicationId)
                   .NotEmpty();
            RuleFor(x => x.StageType)
                    .NotEmpty();
            RuleFor(x => x.ScheduledAt)
                    .NotEmpty();
            RuleFor(x => x.InterviewerId)
                    .NotEmpty();

        }
    }
    #endregion
}
