using ApiForMeetly.Interfaces;
using ApiForMeetly.Requests;
using ApiForMeetly.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Controllers
{
    public class MatchController : Controller
    {
        private readonly IMatchService _matchService;

        public MatchController(IMatchService matchService)
        {
            _matchService = matchService;
        }

        [HttpGet]
        [Route("GetMatches/{userId}")]
        public async Task<IActionResult> GetMatches(int userId)
        {
            return await _matchService.GetUserMatchesAsync(userId);
        }

        [HttpGet]
        [Route("GetMatchMessages/{matchId}/{userId}")]
        public async Task<IActionResult> GetMessages(int matchId, int userId)
        {
            return await _matchService.GetMatchMessagesAsync(matchId, userId);
        }

        [HttpPost]
        [Route("MarkRead")]
        public async Task<IActionResult> MarkRead(int matchId, int userId)
        {
            return await _matchService.MarkMessagesAsReadAsync(matchId, userId);
        }


    }
}
