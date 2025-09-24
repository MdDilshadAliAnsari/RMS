using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using RMS.Application.Offers;
using RMS.Application.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.OTP
{

    #region OTP Query
    public record GetUserOTPQuery : IRequest<List<OTPDto>>;
    public class GetUserOTPsQueryHandler : IRequestHandler<GetAllOTPQuery, List<OTPDto>>
    {
        private readonly IAppDbContext _context;

        public GetUserOTPsQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<OTPDto>> Handle(GetAllOTPQuery request, CancellationToken cancellationToken)
        {
            return await _context.USERSOTP
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                .Select(j => new OTPDto
                { 
                    Id = j.Id,
                    UserType = j.UserType,
                    Email = j.Email,
                    CompanyId = j.CompanyId ?? Guid.Empty,
                    OTP = j.OTP,
                    IsValidateOTP = j.IsValidateOTP,
                    OTPCreatedAt = j.OTPCreatedAt,
                    OTPValidateAt = j.OTPValidateAt,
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
