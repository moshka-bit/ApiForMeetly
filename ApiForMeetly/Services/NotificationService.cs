using ApiForMeetly.DatabaseContext;
using ApiForMeetly.Interfaces;
using ApiForMeetly.Models;
using ApiForMeetly.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace ApiForMeetly.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ContextDb _context;

        public NotificationService(ContextDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> SendNotificationAsync(int userId, string text)
        {
            var notification = new Notification
            {
                UserId = userId,
                Text = text,
                Read = false,
                CreatedAt = DateTime.Now
            };

            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new 
            { 
                status = true
            });
        }

        public async Task<IActionResult> MarkNotificationAsReadAsync(int notificationId)
        {
            var note = await _context.Notifications.FindAsync(notificationId);

            note.Read = true;

            await _context.SaveChangesAsync();
            
            return new OkObjectResult(new 
            { 
                status = true 
            });
        }
    }
}