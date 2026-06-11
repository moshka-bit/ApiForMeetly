using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiForMeetly.Models
{
    public class Message
    {
        [Key]
        public int Id { get; set; }
        public string Text { get; set; }
        public bool Read { get; set; }
        public DateTime CreatedAt { get; set; }

        [ForeignKey("Match")]
        public int MatchId { get; set; }
        public Match Match { get; set; }
        
        [ForeignKey("Sender")]
        public int SenderId { get; set; }
        public User Sender { get; set; }
    }
}
