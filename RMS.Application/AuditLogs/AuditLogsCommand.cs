using FluentValidation;
using MediatR;
using RMS.Application.ApplicationStages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.AuditLogs
{
    #region Create AuditLogsDto
    public record CreateAuditLogsCommand(
            Guid Id, string? Entity, Guid EntityId, string Action, string Data, DateTime CreatedAt,Guid CreatedBy, DateTime ModifyAt, Guid ModifyBy,Guid compId) : IRequest<Guid>;


    

    public class CreateAuditLogsCommandValidator : AbstractValidator<CreateAuditLogsCommand>
    {
        public CreateAuditLogsCommandValidator()
        {
            RuleFor(x => x.Entity)
                .NotEmpty();
            RuleFor(x => x.EntityId)
              .NotEmpty();
            RuleFor(x => x.Action)
             .NotEmpty();
      

        }
    }

    #endregion
    #region Get Select All AuditLogs
    public record GetAllAuditLogsQuery(Guid compId) : IRequest<List<AuditLogsDto>>;
    public class GetAllAuditLogsQueryValidator : AbstractValidator<GetAllAuditLogsQuery>
    {
        public GetAllAuditLogsQueryValidator()
        {
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Select AuditLogs By Id
    public record GetAuditLogsByIdQuery(Guid Id, Guid compId) : IRequest<AuditLogsDto>;

    public class GetAuditLogsByIdQueryValidator : AbstractValidator<GetAuditLogsByIdQuery>
    {
        public GetAuditLogsByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Delete AuditLogs 
    public record DeleteAuditLogsCommand(Guid Id, Guid DoneBy, Guid compId) : IRequest;
    public class DeleteAuditLogsCommandValidator : AbstractValidator<DeleteAuditLogsCommand>
    {
        public DeleteAuditLogsCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
        }

    }
    #endregion
    #region Update Applications   
    public record UpdAuditLogsCommand(
            Guid Id, string? Entity, Guid EntityId, string Action, string Data,  DateTime ModifyAt, Guid ModifyBy, Guid compId) : IRequest;


    public class UpdateAuditLogsCommandValidator : AbstractValidator<UpdAuditLogsCommand>
    {
        public UpdateAuditLogsCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.Entity)
                .NotEmpty();
            RuleFor(x => x.EntityId)
              .NotEmpty();
            RuleFor(x => x.Action)
             .NotEmpty();

        }
    }
    #endregion
}
