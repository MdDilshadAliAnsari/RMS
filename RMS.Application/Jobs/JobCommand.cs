using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;   // <-- this is required
using MediatR;
using RMS.Domain.Entities;
 

namespace RMS.Application.Jobs
{
    #region Create Job
     public record CreateJobCommand(
          //string Code, string Title, string? Dept, string? Location, string Description, int? MinExp, int? MaxExp, string? SalaryRange,
          //                            int? Status, Guid? CreatedBy, Guid? ModifyBy
   Guid Id,
   string Code,
   string Title,
   string? Dept,
   string? Location,
   string Description,
   int? MinExp,
   int? MaxExp,
   string? SalaryRange,
   int? Status,
   DateTime? CreatedAt,
   Guid? CreatedBy,
   DateTime? ModifyAt,
   Guid? ModifyBy,
      Guid? compId
         ) : IRequest<Guid>;


    public class CreateJobCommandValidator : AbstractValidator<CreateJobCommand>
    {
        public CreateJobCommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .MaximumLength(50);
            RuleFor(x => x.compId)
                .NotEmpty();
            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(200);
        }
    }

    #endregion
    #region Get Select All Jobs
   public record GetAllJobsQuery(Guid? compId) : IRequest<List<jobDto>>;
    public class GetAllJobsQueryValidator : AbstractValidator<GetAllJobsQuery>
    {
        public GetAllJobsQueryValidator()
        { 
            RuleFor(x => x.compId).NotEmpty();

        }
    }
    #endregion
    #region Select  Job By Id
    public record GetJobByIdQuery(Guid Id, Guid? compId) : IRequest<jobDto>;

    public class GetJobByIdQueryValidator : AbstractValidator<GetJobByIdQuery>
    {
        public GetJobByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Delete Job 
    public record DeleteJobCommand(Guid Id, Guid DoneBy, Guid? compId) : IRequest;
    public class DeleteJobCommandValidator : AbstractValidator<DeleteJobCommand>
    {
        public DeleteJobCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
        }
 
    }
    #endregion
    #region Update Job Command
    public record UpdateJobCommand(
       Guid Id,
       string Code,
       string Title,
       string? Dept,
       string? Location,
       string Description,
       int? MinExp,
       int? MaxExp,
       string? SalaryRange,
       int? Status,
       DateTime? Modifyat,    // ✅ no need for CreatedAt/CreatedBy here
       Guid? ModifyBy  ,
       Guid? compId
    ) : IRequest;

    public class UpdateJobCommandValidator : AbstractValidator<UpdateJobCommand>
    {
        public UpdateJobCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        }
    }
    #endregion






}
