using ApiForMeetly.Interfaces;
using ApiForMeetly.Requests;
using ApiForMeetly.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Controllers
{
    public class SwipeController : Controller
    {
        private readonly ISwipeService _swipeService;

        public SwipeController(ISwipeService swipeService)
        {
            _swipeService = swipeService;
        }

        [HttpGet]
        [Route("GetDiscover/{userId}")]
        public async Task<IActionResult> GetDiscover(int userId)
        {
            return await _swipeService.GetDiscoverUsersAsync(userId);
        }

        [HttpPost]
        [Route("Swipe")]
        public async Task<IActionResult> Swipe(int likerId, int likedId, bool isLike)
        {
            return await _swipeService.SwipeAsync(likerId, likedId, isLike);
        }





    }
}
