using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Interfaces
{
    public interface IMatchService
    {
        Task<IActionResult> GetUserMatchesAsync(int userId); // список чатов
        Task<IActionResult> GetMatchMessagesAsync(int matchId, int userId); // сообщения в чате
        Task<IActionResult> MarkMessagesAsReadAsync(int matchId, int userId); // отметить прочитанными
    }
}
