using POE_PART_TWO.Models;
namespace POE_PART_TWO.Models
{
    public class AppClaims
    {
        public int ClaimId { get; set; }
        public string LecturerName { get; set; }
        public DateTime SubmissionDate { get; set; }
        public int TotalHours { get; set; }
        public string Status { get; set; }
    }
}
