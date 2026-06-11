namespace ApiForMeetly.Requests
{
    public class RegUserModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public int CityId { get; set; }
        public int GenderId { get; set; }
        public int GoalId { get; set; }
        public int GenderPreferenceId { get; set; }
        public DateOnly Birthdate { get; set; }
    }
}
