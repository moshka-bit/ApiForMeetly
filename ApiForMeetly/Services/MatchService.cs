using ApiForMeetly.DatabaseContext;
using ApiForMeetly.Interfaces;
using ApiForMeetly.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiForMeetly.Services
{
    public class MatchService : IMatchService
    {
        private readonly ContextDb _context;

        public MatchService(ContextDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> GetUserMatchesAsync(int userId)
        {
            var matches = await _context.Matches
                .Include(m => m.User1)
                .Include(m => m.User2)
                .Include(m => m.Messages) 
                .Where(m => m.User1Id == userId || m.User2Id == userId)
                .OrderByDescending(m => m.CreatedAt) 
                .Select(m => new
                {
                    matchId = m.Id,
                    otherUser = m.User1Id == userId ?
                        new { m.User2.Id, m.User2.FullName } :
                        new { m.User1.Id, m.User1.FullName },

                    otherUserAvatarUrl = _context.Avatars
                        .Where(a => a.UserId == (m.User1Id == userId ? m.User2Id : m.User1Id))
                        .OrderByDescending(a => a.Id) 
                        .Select(a => a.Url)
                        .FirstOrDefault(),

                    lastMessage = m.Messages
                        .OrderByDescending(msg => msg.CreatedAt)
                        .Select(msg => new
                        {
                            msg.Text,
                            msg.CreatedAt,
                            msg.Read,
                            msg.SenderId
                        })
                        .FirstOrDefault()
                })
                .ToListAsync();

            return new OkObjectResult(new 
            { 
                data = matches, 
                status = true 
            });
        }

        public async Task<IActionResult> GetMatchMessagesAsync(int matchId, int userId)
        {
            var messages = await _context.Messages
                .Where(m => m.MatchId == matchId)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();

            return new OkObjectResult(new 
            { 
                data = messages, 
                status = true 
            });
        }

        public async Task<IActionResult> MarkMessagesAsReadAsync(int matchId, int userId)
        {
            var unreadMessages = await _context.Messages
                .Where(m => m.MatchId == matchId && m.SenderId != userId && !m.Read)
                .ToListAsync();

            if (unreadMessages.Any())
            {
                foreach (var msg in unreadMessages)
                {
                    msg.Read = true;
                }
                await _context.SaveChangesAsync();
            }

            return new OkObjectResult(new 
            { 
                status = true 
            });
        }
    }
}