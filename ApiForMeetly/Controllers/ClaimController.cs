using ApiForMeetly.Interfaces;
using ApiForMeetly.Requests;
using ApiForMeetly.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Controllers
{
    public class ClaimController : Controller
    {
        private readonly IClaimService _claimService;

        public ClaimController(IClaimService claimService)
        {
            _claimService = claimService;
        }

        [HttpPost]
        [Route("Send")]
        public async Task<IActionResult> Send(int reporterId, int reportedId, string text)
        {
            return await _claimService.SendClaimAsync(reporterId, reportedId, text);
        }

        [HttpGet]
        [Route("GetUserClaims/{userId}")]
        public async Task<IActionResult> GetUserClaims(int userId)
        {
            return await _claimService.GetUserClaimsAsync(userId);
        }

        [HttpGet]
        [Route("GetClaimsOnUser/{userId}")]
        public async Task<IActionResult> GetClaimsOnUser(int userId)
        {
            return await _claimService.GetClaimsOnUserAsync(userId);
        }


    }
}
