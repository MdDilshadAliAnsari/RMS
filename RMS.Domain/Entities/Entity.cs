using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace RMS.Domain
{
    // ======================
    // Entities
    // ======================
    public class CompanyMaster
    {
        public Guid Id { get; set; } 
       
        [Required, MaxLength(50)]
        public string CompCode { get; set; } = string.Empty;
        
        [Required, MaxLength(200)]
        public string CompName { get; set; } = string.Empty; 
      
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
       
        public Guid? CreatedBy { get; set; }

        public DateTime ModifyAt { get; set; } = DateTime.UtcNow;
        
        public Guid? ModifyBy { get; set; }
        
        public int? IsDeleted { get; set; }
      
    }
    public class Job
    {
        public Guid         Id                          { get; set; }

        [Required, MaxLength(50)]
        public string       Code                        { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string       Title                       { get; set; } = string.Empty;

        [MaxLength(100)]
        public string       Dept                        { get; set; } = string.Empty;

        [MaxLength(100)]
        public string       Location                    { get; set; } = string.Empty;

        public string       Description                 { get; set; } = string.Empty;

        public int?         MinExp                      { get; set; }
        public int?         MaxExp                      { get; set; }

        [MaxLength(100)]
        public string       SalaryRange                 { get; set; } = string.Empty;

        public JobStatus    Status                      { get; set; }

        public DateTime     CreatedAt                   { get; set; } = DateTime.UtcNow;
        public Guid?        CreatedBy                   { get; set; }

        public DateTime     ModifyAt                    { get; set; } = DateTime.UtcNow;
        public Guid?        ModifyBy                    { get; set; }
        public int?         IsDeleted                   { get; set; }
        public Guid?        CompanyId                   { get; set; }
        public ICollection<App> Applications    { get; set; } = new List<App>();
    }
     
    public class User
    {
        public Guid?            Id { get; set; } 

        [Required, MaxLength(100)]
        public string?           Username { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(200)]
        public string?          Email { get; set; } = string.Empty;

        public int?             Status { get; set; }  
        public DateTime?        CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid?            CreatedBy { get; set; }
        public DateTime?        ModifyAt { get; set; } = DateTime.UtcNow;
        public Guid?            ModifyBy { get; set; }

        public int?             IsDeleted { get; set; }
        public Guid? CompanyId { get; set; }
    }

    public class Tag
    {
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid? CreatedBy { get; set; }

        public DateTime ModifyAt { get; set; } = DateTime.UtcNow;
        public Guid? ModifyBy { get; set; }
        public int? IsDeleted { get; set; }
        public Guid? CompanyId { get; set; }
        // Navigation
        public ICollection<CandidateTag>? CandidateTags { get; set; } = new List<CandidateTag>();
    }
     
    public class Candidate
    {
        public Guid Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        public string Skills { get; set; } = string.Empty;

        public int ExperienceYears { get; set; }

        public decimal CurrentCTC { get; set; }
        public decimal ExpectedCTC { get; set; }

        public string? ResumeUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid?    CreatedBy { get; set; }

        public DateTime  ModifyAt { get; set; } = DateTime.UtcNow;
        public Guid?    ModifyBy { get; set; }
        public int? IsDeleted { get; set; }
        public Guid? CompanyId { get; set; }

        // Navigation
        public ICollection<App> Applications { get; set; } = new List<App>();
        public ICollection<CandidateTag> CandidateTags { get; set; } = new List<CandidateTag>();
    }
 
    public class App
    { 
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public Guid CandidateId { get; set; }

        public StageType? CurrentStage { get; set; }
        public DateTime AppliedOn { get; set; }

        [MaxLength(100)]
        public string Source { get; set; } = string.Empty;

        public int Score { get; set; }
        public ApplicationStatus? Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid? CreatedBy { get; set; }

        public DateTime ModifyAt { get; set; } = DateTime.UtcNow;
        public Guid? ModifyBy { get; set; }
        public int? IsDeleted { get; set; }
        public Guid? CompanyId { get; set; }
        // Navigation
        public Job Job { get; set; } = default!;
        public Candidate Candidate { get; set; } = default!;
        public ICollection<AppStage> Stages { get; set; } = new List<AppStage>();
        public Offer? Offer { get; set; }
    }

    public class AppStage
    {
        public Guid Id { get; set; }
        public Guid ApplicationId { get; set; }

        public StageType StageType { get; set; }
        public DateTime? ScheduledAt { get; set; }
        public Guid? InterviewerId { get; set; }

        public string? Feedback { get; set; }

        public StageOutcome Outcome { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid? CreatedBy { get; set; }

        public DateTime ModifyAt { get; set; } = DateTime.UtcNow;
        public Guid? ModifyBy { get; set; }
        public int? IsDeleted { get; set; }
        public Guid? CompanyId { get; set; }
        // Navigation
        public App Application { get; set; } = default!;
        public User? Interviewer { get; set; }
    }

    public class Offer
    {
        public Guid Id { get; set; }
        public Guid ApplicationId { get; set; }
        public decimal ProposedCTC { get; set; }
        public DateTime JoiningDate { get; set; }
        public OfferStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid? CreatedBy { get; set; }

        public DateTime ModifyAt { get; set; } = DateTime.UtcNow;
        public Guid? ModifyBy { get; set; }
        public int? IsDeleted { get; set; }
        public Guid? CompanyId { get; set; }
        // Navigation
        public App Application { get; set; } = default!;
    }

    
    public class CandidateTag
    {
        public Guid Id { get; set; }
        public Guid CandidateId { get; set; }
        public Guid TagId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid? CreatedBy { get; set; }

        public int? IsDeleted { get; set; }
        public DateTime ModifyAt { get; set; } = DateTime.UtcNow;
        public Guid? ModifyBy { get; set; }
        public Guid? CompanyId { get; set; }
        // Navigation
        public Candidate Candidate { get; set; } = default!;
        public Tag Tag { get; set; } = default!;
    }

    public class Note
    {
        public Guid Id { get; set; }

        [Required, MaxLength(50)]
        public string EntityType { get; set; } = string.Empty; // Job, Candidate, Application

        public Guid EntityId { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid? CreatedBy { get; set; }

        public DateTime ModifyAt { get; set; } = DateTime.UtcNow;
        public Guid? ModifyBy { get; set; }
        public int? IsDeleted { get; set; }
        public Guid? CompanyId { get; set; }
        // Navigation
        public User Creator { get; set; } = default!;
    }

    public class AuditLog
    {
        public Guid Id { get; set; }

        [Required, MaxLength(50)]
        public string Entity { get; set; } = string.Empty;

        public Guid EntityId { get; set; }

        [Required, MaxLength(50)]
        public string Action { get; set; } = string.Empty;

        public string Data { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid? CreatedBy { get; set; }

        public DateTime ModifyAt { get; set; } = DateTime.UtcNow;
        public Guid? ModifyBy { get; set; }
        public int? IsDeleted { get; set; }
        public Guid? CompanyId { get; set; }
        // Navigation
        public User Actor { get; set; } = default!;
    }


    public class USEROTP
    {
        public Guid          Id                 { get; set; } 
        public UserType?     UserType           { get; set; }
        public string        Email              { get; set; } = string.Empty;
        public string        OTP                { get; set; } = string.Empty; 
        public int          IsValidateOTP       { get; set; } 
        public DateTime     OTPCreatedAt        { get; set; } = DateTime.UtcNow;
        public DateTime     OTPValidateAt       { get; set; } = DateTime.UtcNow; 
        public DateTime     CreatedAt           { get; set; } = DateTime.UtcNow;
        public Guid?        CreatedBy           { get; set; } 
        public DateTime     ModifyAt            { get; set; } = DateTime.UtcNow;
        public Guid?        ModifyBy            { get; set; }
        public int?         IsDeleted           { get; set; }
        public Guid? CompanyId { get; set; }
    }

    public class AUTHTOKEN
    {
        public Guid         Id              { get; set; }
        public Guid        UserId          { get; set; }
        public string       TOKEN           { get; set; } = string.Empty;
        public string       REFRESHTOKEN    { get; set; } = string.Empty;
        public string       TOKENTYPE       { get; set; } = string.Empty; 
        public DateTime     ISSUEDAT        { get; set; } = DateTime.UtcNow;
        public DateTime     EXPIREDAT       { get; set; } = DateTime.UtcNow;
        public int?         ISREVOKED       { get; set; }
        public string       IPADDRESS       { get; set; } = string.Empty;
        public string       USERAGENT       { get; set; } = string.Empty;
        public DateTime     CreatedAt       { get; set; } = DateTime.UtcNow;
        public Guid?        CreatedBy       { get; set; }
        public DateTime     ModifyAt        { get; set; } = DateTime.UtcNow;
        public Guid?        ModifyBy        { get; set; }
        public int?         IsDeleted       { get; set; }
        public Guid? CompanyId { get; set; }
    }
}
