using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Interfaces
{
    public interface ISwipeService
    {
        Task<IActionResult> GetDiscoverUsersAsync(int currentUserId); // анкеты для свайпа
        Task<IActionResult> SwipeAsync(int likerId, int likedId, bool isLike); // лайк/дизлайк
    }
}
