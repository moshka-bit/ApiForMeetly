using ApiForMeetly.DatabaseContext;
using ApiForMeetly.Interfaces;
using ApiForMeetly.Models;
using ApiForMeetly.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiForMeetly.Services
{
    public class SwipeService : ISwipeService
    {
        private readonly ContextDb _context;

        public SwipeService(ContextDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> GetDiscoverUsersAsync(int currentUserId)
        {
            var currentUser = await _context.Users
                .Include(u => u.Gender)
                .Include(u => u.GenderPreference)
                .Include(u => u.City)
                .FirstOrDefaultAsync(u => u.Id == currentUserId);


            int currentUserAge = CalculateAge(currentUser.Birthdate);
            int minAge = Math.Max(18, currentUserAge - 5);
            int maxAge = currentUserAge + 5;

            // исключения
            var swipedIds = await _context.Swipes
                .Where(s => s.LikerId == currentUserId)
                .Select(s => s.LikedId)
                .ToListAsync();

            var blockedByOthers = await _context.Blockings
                .Where(b => b.BlockedId == currentUserId)
                .Select(b => b.BlockerId)
                .ToListAsync();

            var blockedByUser = await _context.Blockings
                .Where(b => b.BlockerId == currentUserId)
                .Select(b => b.BlockedId)
                .ToListAsync();

            var excludeIds = new List<int> { currentUserId };
            excludeIds.AddRange(swipedIds);
            excludeIds.AddRange(blockedByOthers);
            excludeIds.AddRange(blockedByUser);
            excludeIds = excludeIds.Distinct().ToList();

            // дата для фильтрации по возрасту
            var today = DateOnly.FromDateTime(DateTime.Today);
            var minBirthdate = today.AddYears(-maxAge - 1).AddDays(1);
            var maxBirthdate = today.AddYears(-minAge);

            // основной запрос
            var discoverUser = await _context.Users
                .Where(u => !excludeIds.Contains(u.Id))
                .Where(u => u.RoleId == 1)
                .Where(u => u.CityId == currentUser.CityId)
                .Where(u => u.Birthdate >= minBirthdate && u.Birthdate <= maxBirthdate)
                .Where(u => u.GenderId == currentUser.GenderPreferenceId || currentUser.GenderPreferenceId == 3) 
                .Where(u => currentUser.GenderId == u.GenderPreferenceId || u.GenderPreferenceId == 3)
                .OrderBy(u => Guid.NewGuid())
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.About,
                    u.Birthdate,
                    u.GenderId,
                    GenderName = u.Gender != null ? u.Gender.Name : null,
                    u.GoalId,
                    GoalName = u.Goal != null ? u.Goal.Name : null,
                    u.CityId,
                    CityName = u.City != null ? u.City.Name : null,
                    u.EducationId,
                    EducationName = u.Education != null ? u.Education.Name : null,
                    AvatarUrl = _context.Avatars
                        .Where(a => a.UserId == u.Id)
                        .Select(a => a.Url)
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();

            if (discoverUser == null)
            {
                return new OkObjectResult(new
                {
                    status = true,
                    hasMore = false,
                    data = (object)null
                });
            }

            var userWithAge = new
            {
                discoverUser.Id,
                discoverUser.FullName,
                discoverUser.About,
                discoverUser.Birthdate,
                Age = CalculateAge(discoverUser.Birthdate),
                discoverUser.GenderId,
                discoverUser.GenderName,
                discoverUser.GoalId,
                discoverUser.GoalName,
                discoverUser.CityId,
                discoverUser.CityName,
                discoverUser.EducationId,
                discoverUser.EducationName,
                discoverUser.AvatarUrl
            };

            return new OkObjectResult(new
            {
                status = true,
                hasMore = true,
                data = userWithAge
            });
        }

        private static int CalculateAge(DateOnly birthdate)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - birthdate.Year;

            if (birthdate > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        public async Task<IActionResult> SwipeAsync(int likerId, int likedId, bool isLike)
        {
            var swipe = new Swipe 
            { 
                LikerId = likerId, 
                LikedId = likedId, 
                IsLike = isLike, 
                CreatedAt = DateTime.Now 
            };
            
            await _context.Swipes.AddAsync(swipe);
            await _context.SaveChangesAsync();

            if (isLike)
            {
                var reverseSwipe = await _context.Swipes.FirstOrDefaultAsync(s => s.LikerId == likedId && s.LikedId == likerId && s.IsLike);
                if (reverseSwipe != null)
                {
                    await _context.Matches.AddAsync(new Match 
                    { 
                        User1Id = likerId, 
                        User2Id = likedId, 
                        CreatedAt = DateTime.Now 
                    });

                    await _context.SaveChangesAsync();
                }
            }
            return new OkObjectResult(new 
            { 
                status = true 
            });
        }
    }
}
