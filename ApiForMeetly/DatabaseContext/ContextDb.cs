using ApiForMeetly.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiForMeetly.DatabaseContext
{
    public class ContextDb : DbContext
    {
        public ContextDb(DbContextOptions<ContextDb> options) : base(options)
        {

        }
        public DbSet<Avatar> Avatars { get; set; }
        public DbSet<Blocking> Blockings { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Swipe> Swipes { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Gender> Genders { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<EducationLevel> EducationLevels { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<GenderPreference> GenderPreferences { get; set; }
    }
}
