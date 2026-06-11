using ApiForMeetly.DatabaseContext;
using ApiForMeetly.Interfaces;
using ApiForMeetly.Models;
using ApiForMeetly.Requests;
using ApiForMeetly.UniversalMethods;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiForMeetly.Services
{
    public class UserService : IUserService
    {
        private readonly ContextDb _context;

        private readonly jwtGenerator _jwtGenerator;

        public UserService(ContextDb context, jwtGenerator jwtGenerator)
        {
            _context = context;
            _jwtGenerator = jwtGenerator;
        }

        public async Task<IActionResult> AddAvatarAsync(int userId, string avatarUrl)
        {
            if (userId == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            if (string.IsNullOrEmpty(avatarUrl))
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }


            var avatar = new Avatar()
            {
                Url = avatarUrl,
                UserId = userId
            };

            await _context.AddAsync(avatar);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }

        public async Task<IActionResult> AuthUserAsync(AuthUserModel loginData)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginData.Email && u.Password == loginData.Password);

            if (user == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false
                });
            }

            string token = _jwtGenerator.GenerateToken(new LoginPassword()
            {
                UserId = user.Id,
                RoleId = user.RoleId
            });

            await _context.Sessions.AddAsync(new Session
            {
                Token = token,
                UserId = user.Id
            });

            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                token
            });
        }

        public async Task<IActionResult> DeleteAvatarAsync(int avatarId)
        {
            if (avatarId == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            var avatar = await _context.Avatars.FirstOrDefaultAsync(c => c.Id == avatarId);

            if (avatar == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false
                });
            }

            _context.Avatars.Remove(avatar);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }

        public async Task<IActionResult> DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false
                });
            }

            var claims = _context.Claims.Where(c => c.ReporterId == userId || c.ReportedId == userId);
            _context.Claims.RemoveRange(claims);

            var blockings = _context.Blockings.Where(b => b.BlockerId == userId || b.BlockedId == userId);
            _context.Blockings.RemoveRange(blockings);

            var swipes = _context.Swipes.Where(s => s.LikerId == userId || s.LikedId == userId);
            _context.Swipes.RemoveRange(swipes);

            var matches = _context.Matches.Where(m => m.User1Id == userId || m.User2Id == userId);
            var matchIds = matches.Select(m => m.Id).ToList();

            var messages = _context.Messages.Where(m => matchIds.Contains(m.MatchId));
            _context.Messages.RemoveRange(messages);

            _context.Matches.RemoveRange(matches);

            var notifications = _context.Notifications.Where(n => n.UserId == userId);
            _context.Notifications.RemoveRange(notifications);

            var sessions = _context.Sessions.Where(s => s.UserId == userId);
            _context.Sessions.RemoveRange(sessions);

            var avatars = _context.Avatars.Where(a => a.UserId == userId);
            _context.Avatars.RemoveRange(avatars);

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }

        public async Task<IActionResult> GetUserAvatarsAsync(int userId)
        {
            if (userId == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            var avatars = await _context.Avatars.Where(a => a.UserId == userId).ToListAsync();

            if (avatars == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false
                });
            }

            return new OkObjectResult(new
            {
                data = new { avatars = avatars },
                status = true
            });
        }

        public async Task<IActionResult> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(c => c.Id == userId);
            
            return new OkObjectResult(new
            {
                data = new { user = user },
                status = true
            });
        }

        public async Task<IActionResult> RegUserAsync(RegUserModel newUser)
        {
            if (string.IsNullOrEmpty(newUser.FullName))
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            if (string.IsNullOrEmpty(newUser.Email))
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            if (newUser.Password.Length < 6)
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            var eighteenYearsAgo = DateOnly.FromDateTime(DateTime.Today.AddYears(-18));

            if (newUser.Birthdate > eighteenYearsAgo)
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(c =>
                c.Email.ToLower() == newUser.Email.ToLower());

            if (existingUser != null)
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            var user = new User()
            {
                FullName = newUser.FullName,
                Email = newUser.Email,
                Password = newUser.Password,
                GenderId = newUser.GenderId,
                GoalId = newUser.GoalId,
                GenderPreferenceId = newUser.GenderPreferenceId,
                Birthdate = newUser.Birthdate,
                CityId = newUser.CityId,
                CreatedAt = DateTime.Now,
                RoleId = 1
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }

        public async Task<IActionResult> UpdateUserAsync(int userId, UpdateUserModel updateData)
        {
            if (userId == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(c => c.Id == userId);

            if (existingUser == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false
                });
            }

            if (string.IsNullOrEmpty(updateData.FullName))
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            var eighteenYearsAgo = DateOnly.FromDateTime(DateTime.Today.AddYears(-18));

            if (updateData.Birthdate > eighteenYearsAgo)
            {
                return new BadRequestObjectResult(new
                {
                    status = false
                });
            }

            existingUser.FullName = updateData.FullName;
            existingUser.CityId = updateData.CityId;
            existingUser.About = updateData.About ?? string.Empty;
            existingUser.GenderId = updateData.GenderId;       
            existingUser.GoalId = updateData.GoalId;         
            existingUser.EducationId = updateData.EducationId; 
            existingUser.GenderPreferenceId = updateData.GenderPreferenceId;
            existingUser.Birthdate = updateData.Birthdate;


            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }
        
        public async Task<IActionResult> GetCitiesAsync()
        {
            // Достаем все города из базы и сортируем по алфавиту для удобства
            var cities = await _context.Cities.OrderBy(c => c.Name).ToListAsync();
    
            return new OkObjectResult(new
            {
                status = true,
                data = cities
            });
        }
        
        public async Task<IActionResult> GetGenderPreferencesAsync()
        {
            // Получаем все записи из таблицы GenderPreferences
            var preferences = await _context.GenderPreferences.OrderBy(p => p.Id).ToListAsync();
    
            return new OkObjectResult(new
            {
                status = true,
                data = preferences
            });
        }
        
        public async Task<IActionResult> GetEducationsAsync()
        {
            // Получаем все записи из таблицы Educations (Среднее, Высшее и т.д.)
            var educations = await _context.EducationLevels.OrderBy(e => e.Id).ToListAsync();
    
            return new OkObjectResult(new
            {
                status = true,
                data = educations
            });
        }
    }
}
