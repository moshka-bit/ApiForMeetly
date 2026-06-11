using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Interfaces
{
    public interface IClaimService
    {
        Task<IActionResult> SendClaimAsync(int reporterId, int reportedId, string text); // отправить жалобу
        Task<IActionResult> GetUserClaimsAsync(int userId); // жалобы от пользователя
        Task<IActionResult> GetClaimsOnUserAsync(int userId); // жалобы на пользователя
    }
}
