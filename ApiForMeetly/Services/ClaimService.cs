using ApiForMeetly.DatabaseContext;
using ApiForMeetly.Interfaces;
using ApiForMeetly.Models;
using ApiForMeetly.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiForMeetly.Services
{
    public class ClaimService : IClaimService
    {
        private readonly ContextDb _context;

        public ClaimService(ContextDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> SendClaimAsync(int reporterId, int reportedId, string text)
        {
            var claim = new Claim { ReporterId = reporterId, ReportedId = reportedId, Text = text, CreatedAt = DateTime.Now };
            
            await _context.Claims.AddAsync(claim);
            await _context.SaveChangesAsync();
            
            return new OkObjectResult(new 
            { 
                status = true 
            });
        }

        public async Task<IActionResult> GetUserClaimsAsync(int userId)
        {
            var claims = await _context.Claims.Where(c => c.ReporterId == userId).ToListAsync();

            return new OkObjectResult(new
            {
                data = claims,
                status = true
            });
        }

        public async Task<IActionResult> GetClaimsOnUserAsync(int userId)
        {
            var claims = await _context.Claims.Where(c => c.ReportedId == userId).ToListAsync();

            return new OkObjectResult(new
            {
                data = claims,
                status = true
            });
        }
    }
}
