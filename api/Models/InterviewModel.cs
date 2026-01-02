namespace api.Models
{
    /// Request to schedule an interview round for an application, including panel members.
    public class InterviewRoundCreateRequest
    {
        public int ApplicationId { get; set; }

        // Round number in sequence (1 = first round)
        public int RoundNo { get; set; }

        // e.g., "Technical", "HR", "Managerial"
        public string RoundType { get; set; }

        public DateTime ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }

        // Physical location or online meeting link
        public string LocationOrLink { get; set; }

        // Creator user id
        public int CreatedBy { get; set; }

        // Panel members (interviewers)
        public List<InterviewPanelMemberDto> PanelMembers { get; set; } = new();
    }


    /// A panel member assigned to an interview round.
    public class InterviewPanelMemberDto
    {
        public int UserId { get; set; }
        public string Role { get; set; }    // e.g., "Lead", "Tech"
    }


    /// Response after creating an interview round.
    public class InterviewRoundCreatedDto
    {
        public int RoundId { get; set; }
        public int ApplicationId { get; set; }
        public int RoundNo { get; set; }
        public string RoundType { get; set; }
        public DateTime ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public string LocationOrLink { get; set; }
        public string Status { get; set; }
    }


    /// Represents an interview round for an application with basic details.
    public class InterviewRoundListItemDto
    {
        public int RoundId { get; set; }
        public int ApplicationId { get; set; }
        public int RoundNo { get; set; }
        public string RoundType { get; set; }
        public DateTime ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public string LocationOrLink { get; set; }
        public string Status { get; set; }

        // Optional: comma-separated panel member names (if you want it)
        public string PanelMembers { get; set; }
    }


    /// Request to change interview round status (Scheduled, Completed, Cancelled, NoShow, etc.).
    public class InterviewRoundStatusChangeRequest
    {
        public string Status { get; set; }   // e.g. "Scheduled", "Completed", "Cancelled", "NoShow"
        public int ChangedBy { get; set; }   // user_id of person changing status
    }


    /// Request for an interviewer to submit feedback for a round.
    public class InterviewFeedbackCreateRequest
    {
        public int RoundId { get; set; }        // interview round id
        public int UserId { get; set; }         // interviewer user_id
        public byte OverallRating { get; set; } // 1-5
        public string Comments { get; set; }
    }


    /// Feedback entry returned after creation.
  
    public class InterviewFeedbackDto
    {
        public int FeedbackId { get; set; }
        public int RoundId { get; set; }
        public int UserId { get; set; }
        public byte OverallRating { get; set; }
        public string Comments { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
