using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Interfaces
{
    public interface IBlockService
    {
        Task<IActionResult> BlockUserAsync(int blockerId, int blockedId); // заблокировать
        Task<IActionResult> UnblockUserAsync(int blockerId, int blockedId); // разблокировать
        Task<IActionResult> GetBlockedUsersAsync(int userId); // список заблокированных
    }
}
