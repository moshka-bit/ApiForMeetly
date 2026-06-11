using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiForMeetly.Models
{
    public class Swipe
    {
        [Key]
        public int Id { get; set; }
        public bool IsLike { get; set; }
        public DateTime CreatedAt { get; set; }

        [ForeignKey("Liker")]
        public int LikerId { get; set; }
        public User Liker { get; set; }

        [ForeignKey("Liked")]
        public int LikedId { get; set; }
        public User Liked { get; set; }

    }
}
