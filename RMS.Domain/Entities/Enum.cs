using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Domain.Entities
{

    // ======================
    // Enums
    // ======================

    public enum UserType            { Jobseeker, Employer, Admin }
    public enum JobStatus           { Draft, Open, OnHold, Closed }
    public enum StageType           { Applied, Screening, TechnicalInterview, ManagerInterview, HRInterview, Offer }
    public enum StageOutcome        { Pending, Pass, Fail }
    public enum ApplicationStatus   { Active, Hired, Rejected }
    public enum OfferStatus         { Draft, Released, Accepted, Declined, Withdrawn }
}
