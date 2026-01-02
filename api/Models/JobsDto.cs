namespace api.Models
{
    public class JobDto
    {
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string Description { get; set; }
        public DateTime? PostingDate { get; set; }
        public DateTime? ApplicationDeadline { get; set; }
        public int? StatusId { get; set; }
        public string StatusName { get; set; }
        public string Dept { get; set; }
        public string Location { get; set; }
        public decimal? MinExperience { get; set; }
        public decimal? MaxExperience { get; set; }
        public int? Openings { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Skills { get; set; }
        public int TotalCount { get; set; }
    }
    public class JobDetailDto
    {
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string Description { get; set; }
        public DateTime? PostingDate { get; set; }
        public DateTime? ApplicationDeadline { get; set; }
        public int? StatusId { get; set; }
        public string StatusName { get; set; }
        public string Dept { get; set; }
        public string Location { get; set; }
        public decimal? MinExperience { get; set; }
        public decimal? MaxExperience { get; set; }
        public int? Openings { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string Skills { get; set; }
        public int ApplicationCount { get; set; }
    }

    public class JobCreateDto
    {
        public string JobTitle { get; set; }
        public string Description { get; set; }
        public DateTime? PostingDate { get; set; }
        public DateTime? ApplicationDeadline { get; set; }
        public int? StatusId { get; set; }
        public string Dept { get; set; }
        public string Location { get; set; }
        public decimal? MinExperience { get; set; }
        public decimal? MaxExperience { get; set; }
        public int Openings { get; set; } = 1;
        public int CreatedBy { get; set; }    
        public string SkillIds { get; set; }  
    }
    public class JobUpdateDto
    {
        public string JobTitle { get; set; }
        public string Description { get; set; }
        public DateTime? PostingDate { get; set; }
        public DateTime? ApplicationDeadline { get; set; }
        public int? StatusId { get; set; }
        public string Dept { get; set; }
        public string Location { get; set; }
        public decimal? MinExperience { get; set; }
        public decimal? MaxExperience { get; set; }
        public int? Openings { get; set; }
        public int? UpdatedBy { get; set; }
        // SkillIds semantics:
        // null = don't change skills; "" (empty) = remove all skills; "1,2" = replace with these skills
        public string SkillIds { get; set; }
    }

    public class JobStatusChangeRequest
    {
        public int StatusId { get; set; }
        public string Reason { get; set; }
        public int? SelectedCandidateId { get; set; }
        public int ChangedBy { get; set; }
    }
}
