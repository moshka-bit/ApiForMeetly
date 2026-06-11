using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Interfaces
{
    public interface INotificationService
    {
        Task<IActionResult> SendNotificationAsync(int userId, string text); // получить уведомления
        Task<IActionResult> MarkNotificationAsReadAsync(int notificationId); // отметить прочитанным  
    }
}
