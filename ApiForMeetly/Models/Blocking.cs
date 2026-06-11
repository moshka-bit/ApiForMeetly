using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiForMeetly.Models
{
    public class Blocking
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        [ForeignKey("Blocker")]
        public int BlockerId { get; set; }
        public User Blocker { get; set; }

        [ForeignKey("Blocked")]
        public int BlockedId { get; set; }
        public User Blocked { get; set; }
    }
}
