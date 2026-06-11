using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiForMeetly.Models
{
    public class Claim //жалоба
    {
        [Key]
        public int Id { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsReviewed { get; set; } // обработана ли жалоба

        [ForeignKey("Reporter")]
        public int ReporterId { get; set; }
        public User Reporter { get; set; }

        [ForeignKey("Reported")]
        public int ReportedId { get; set; }
        public User Reported { get; set; }

        
    }
}
