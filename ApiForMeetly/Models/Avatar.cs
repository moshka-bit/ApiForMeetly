using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiForMeetly.Models
{
    public class Avatar
    {
        [Key]
        public int Id { get; set; }
        public string Url { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
