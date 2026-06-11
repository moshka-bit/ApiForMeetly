using ApiForMeetly.Interfaces;
using ApiForMeetly.Requests;
using ApiForMeetly.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Controllers
{
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        [Route("SendNotification/{userId}")]
        public async Task<IActionResult> SendNotification(int userId, string text)
        {
            return await _notificationService.SendNotificationAsync(userId, text);
        }

        [HttpPost]
        [Route("MarkAsRead/{id}")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            return await _notificationService.MarkNotificationAsReadAsync(id);
        }
    }

}
