namespace api.Models
{
    public class CandidateDetailDto
    {
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string CandidateEmail { get; set; }
        public string CandidatePhone { get; set; }
        public string CandidateImage { get; set; }
        public string ResumeUrl { get; set; }
        public string ResumeText { get; set; }
        public DateTime? CreatedAt { get; set; }

        public int? UserId { get; set; }

        public string CandidateSkills { get; set; }
    }
    public class CandidateListItemDto
    {
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string CandidateEmail { get; set; }
        public string CandidatePhone { get; set; }
        public string CandidateImage { get; set; }
        public string ResumeUrl { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UserId { get; set; }

        public string CandidateSkills { get; set; }

        public int TotalCount { get; set; }
    }

    public class CandidateCreateRequest
    {
        public string CandidateName { get; set; }
        public string CandidateEmail { get; set; }
        public string CandidatePhone { get; set; }
        public string CandidateImage { get; set; }
        public string ResumeUrl { get; set; }
        public string ResumeText { get; set; }
        public int? UserId { get; set; }
        public List<int> SkillIds { get; set; } = new();
    }

    public class CandidateApplicationDto
    {
        public int ApplicationId { get; set; }

        public int JobId { get; set; }
        public string JobTitle { get; set; }

        public int? StatusId { get; set; }
        public string StatusName { get; set; }

        public DateTime? AppliedAt { get; set; }
        public DateTime? LastStageAt { get; set; }
        public string Notes { get; set; }
    }

}
