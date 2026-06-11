using System.ComponentModel.DataAnnotations;

namespace ApiForMeetly.Models
{
    public class Gender
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
