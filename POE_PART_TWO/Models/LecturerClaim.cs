using System;
using System.ComponentModel.DataAnnotations;

namespace POE_PART_TWO.Models
{
    public class LecturerClaim
    {
        [Key]
        public int ClaimId { get; set; }

        public string UserId { get; set; } = null!;           
        public string Username { get; set; } = null!;        
        public string FacultyName { get; set; } = null!;      
        public string SessionsCovered { get; set; } = null!;  

        public double HoursWorked { get; set; }
        public double HourlyRate { get; set; }
        public double TotalAmount { get; set; }
        public DateTime SubmissionDate { get; set; }

        public string Status { get; set; } = "Pending";       
        public string? AdditionalNotes { get; set; }          
        public byte[]? ClaimFile { get; set; }               
    }

}
