namespace api.Models
{
    public class ApplicationDto
    {
        public int ApplicationId { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string CandidateEmail { get; set; }
        public string CandidatePhone { get; set; }
        public string CandidateImage { get; set; }
        public string ResumeUrl { get; set; }
        public string ResumeText { get; set; }
        public DateTime? CandidateCreatedAt { get; set; }
        public int? StatusId { get; set; }
        public string StatusName { get; set; }
        public DateTime? AppliedAt { get; set; }
        public DateTime? LastStageAt { get; set; }
        public string Notes { get; set; }
        public string CandidateSkills { get; set; }
        public int TotalCount { get; set; }
    }

    public class ApplicationDetailDto
    {
        public int ApplicationId { get; set; }

        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string JobDescription { get; set; }
        public DateTime? JobPostingDate { get; set; }
        public DateTime? JobApplicationDeadline { get; set; }

        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string CandidateEmail { get; set; }
        public string CandidatePhone { get; set; }
        public string CandidateImage { get; set; }
        public string ResumeUrl { get; set; }
        public string ResumeText { get; set; }
        public DateTime? CandidateCreatedAt { get; set; }

        public int? StatusId { get; set; }
        public string StatusName { get; set; }

        public DateTime? AppliedAt { get; set; }
        public DateTime? LastStageAt { get; set; }
        public string Notes { get; set; }

        // Optional: comma-separated skills
        public string CandidateSkills { get; set; }
    }

    /// Request to create an application linking a candidate to a job.
    public class ApplicationCreateRequest
    {
        public int JobId { get; set; }
        public int CandidateId { get; set; }

        public int StatusId { get; set; }

        // Optional notes
        public string Notes { get; set; }

        public int CreatedBy { get; set; }
    }


    /// Response after creating an application (basic info).
    public class ApplicationCreatedDto
    {
        public int ApplicationId { get; set; }
        public int JobId { get; set; }
        public int CandidateId { get; set; }
        public int StatusId { get; set; }
        public DateTime AppliedAt { get; set; }
        public string Notes { get; set; }
    }

    /// Request to change application status with optional reason.
    public class ApplicationStatusChangeRequest
    {
        public int StatusId { get; set; }
        public string Reason { get; set; }
        public int ChangedBy { get; set; }
    }

    /// Marks an application as joined and creates an employee record.
    public class ApplicationJoiningRequest
    {
        public DateTime JoiningDate { get; set; }

        public string EmployeeNo { get; set; }          // internal employee code
        public string DesignationTitle { get; set; }
        public string EmploymentType { get; set; } = "FullTime"; // must match CHECK in hr_employees
        public int EmploymentStatusId { get; set; }     // lkp_statuses.is_for_employee = 1

        public int CreatedBy { get; set; }              // HR user_id performing the action
    }
}
