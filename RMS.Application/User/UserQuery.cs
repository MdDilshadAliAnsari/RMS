using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using MediatR;

namespace RMS.Application.User
{
    #region Jobs Query
    public record GetUserQuery : IRequest<List<UserDto>>;
    public class GetUserQueryHandler : IRequestHandler<GetAllUserQuery, List<UserDto>>
    {
        private readonly IAppDbContext _context;

        public GetUserQueryHandler(IAppDbContext context)
        {
            _context = context;
        } 
        public async Task<List<UserDto>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users
                .AsNoTracking().Where(j => j.CompanyId == request.compId)
                .Select(j => new UserDto
                {
                    Id = j.Id,
                    Email=j.Email,
                    Username = j.Username,
                    CompanyID = j.CompanyId ?? Guid.Empty,
                    Status = j.Status,
                    IsDeleted = j.IsDeleted,
                    CreatedAt = j.CreatedAt,
                    CreatedBy = j.CreatedBy ?? Guid.Empty,
                    ModifyAt = j.ModifyAt,
                    ModifyBy = j.ModifyBy ?? Guid.Empty 
                }).ToListAsync(cancellationToken);
        }

    }
    #endregion

}
