using ApiForMeetly.DatabaseContext;
using ApiForMeetly.Interfaces;
using ApiForMeetly.Models;
using ApiForMeetly.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiForMeetly.Services
{
    public class BlockService : IBlockService
    {
        private readonly ContextDb _context;

        public BlockService(ContextDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> BlockUserAsync(int blockerId, int blockedId)
        {
            var block = new Blocking 
            { 
                BlockerId = blockerId, 
                BlockedId = blockedId, 
                CreatedAt = DateTime.Now 
            };
            
            await _context.Blockings.AddAsync(block);
            await _context.SaveChangesAsync();
            
            return new OkObjectResult(new 
            { 
                status = true 
            });
        }

        public async Task<IActionResult> UnblockUserAsync(int blockerId, int blockedId)
        {
            var block = await _context.Blockings.FirstOrDefaultAsync(b => b.BlockerId == blockerId && b.BlockedId == blockedId);

            _context.Blockings.Remove(block);
            await _context.SaveChangesAsync();
            
            return new OkObjectResult(new 
            { 
                status = true 
            });
        }

        public async Task<IActionResult> GetBlockedUsersAsync(int userId)
        {
            var blocked = await _context.Blockings
                .Include(b => b.Blocked)
                .Where(b => b.BlockerId == userId)
                .Select(b => new
                {
                    b.Blocked.Id,
                    b.Blocked.FullName,
                    BlockedAt = b.CreatedAt
                })
                .ToListAsync();

            var result = new List<object>();
            foreach (var item in blocked)
            {
                var avatar = await _context.Avatars
                    .FirstOrDefaultAsync(a => a.UserId == item.Id);
        
                result.Add(new
                {
                    item.FullName,
                    AvatarUrl = avatar?.Url,
                    item.BlockedAt
                });
            }

            return new OkObjectResult(new 
            { 
                data = result, 
                status = true 
            });
        }
    }
}
