namespace api.Models
{
    /// Request to create an offer for an application. 
    public class OfferCreateRequest
    {
        public int ApplicationId { get; set; }
        public decimal CtcAnnual { get; set; }
        public string Currency { get; set; } = "INR";
        public int StatusId { get; set; }   // lkp_statuses (is_for_offer = 1)
        public string LetterUrl { get; set; }  // optional, if file already generated
    }

    /// Offer details returned after creation.
    public class OfferDto
    {
        public int OfferId { get; set; }
        public int ApplicationId { get; set; }
        public DateTime OfferedOn { get; set; }
        public decimal CtcAnnual { get; set; }
        public string Currency { get; set; }
        public int StatusId { get; set; }
        public string LetterUrl { get; set; }
    }

    /// Request to change offer status (e.g., Offered, Accepted, Declined, Withdrawn).
    public class OfferStatusChangeRequest
    {
        public int StatusId { get; set; }  // lkp_statuses.status_id, is_for_offer = 1
        public int ChangedBy { get; set; } // user_id making the change (for audit later)
    }


   
}
