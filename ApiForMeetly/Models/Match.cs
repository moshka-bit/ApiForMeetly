using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiForMeetly.Models
{
    public class Match
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        [ForeignKey("User1")]
        public int User1Id { get; set; }
        public User User1 { get; set; }

        [ForeignKey("User2")]
        public int User2Id { get; set; }
        public User User2 { get; set; }

        public ICollection<Message> Messages { get; set; }
    }
}
