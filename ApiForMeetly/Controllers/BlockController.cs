using ApiForMeetly.Interfaces;
using ApiForMeetly.Requests;
using ApiForMeetly.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Controllers
{
    public class BlockController : Controller
    {
        private readonly IBlockService _blockService;

        public BlockController(IBlockService blockService)
        {
            _blockService = blockService;
        }

        [HttpPost]
        [Route("Block")]
        public async Task<IActionResult> Block(int blockerId, int blockedId)
        {
            return await _blockService.BlockUserAsync(blockerId, blockedId);
        }

        [HttpDelete]
        [Route("Unblock")]
        public async Task<IActionResult> Unblock(int blockerId, int blockedId)
        {
            return await _blockService.UnblockUserAsync(blockerId, blockedId);
        }

        [HttpGet]
        [Route("GetBlocked/{userId}")]
        public async Task<IActionResult> GetBlocked(int userId)
        {
            return await _blockService.GetBlockedUsersAsync(userId);
        }


    }
}
