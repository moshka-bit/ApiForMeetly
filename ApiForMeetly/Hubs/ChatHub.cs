using ApiForMeetly.DatabaseContext;
using ApiForMeetly.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ApiForMeetly.Hubs
{
    //[Authorize] // Раскомментируй, когда добавишь авторизацию, чтобы знать Context.UserIdentifier
    public class ChatHub : Hub
    {
        private readonly ContextDb _context;

        public ChatHub(ContextDb context)
        {
            _context = context;
        }

        // 1. Метод для входа в комнату чата (Мэтча)
        // Flutter-клиент должен вызывать этот метод при открытии экрана чата
        public async Task JoinMatchChat(int matchId)
        {
            // Каждая комната будет иметь уникальное имя, например, "match-12"
            await Groups.AddToGroupAsync(Context.ConnectionId, $"match-{matchId}");
        }

        // 2. Метод для выхода из комнаты чата
        // Flutter-клиент должен вызывать этот метод при закрытии экрана чата
        public async Task LeaveMatchChat(int matchId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"match-{matchId}");
        }

        // 3. Метод для отправки сообщения
        public async Task SendMessage(int senderId, int matchId, string text)
        {
            // Валидация входных данных
            if (string.IsNullOrWhiteSpace(text) || matchId <= 0 || senderId <= 0)
            {
                return; // Или можно выбросить HubException
            }

            // А. Проверяем, существует ли мэтч
            var match = await _context.Matches
                .FirstOrDefaultAsync(m => m.Id == matchId);

            if (match == null)
            {
                return; // Мэтч не найден
            }

            // Б. Определяем второго пользователя в чате
            int otherUserId = (match.User1Id == senderId) ? match.User2Id : match.User1Id;

            // В. ПРОВЕРКА БЛОКИРОВКИ: Запрет отправки, если пользователь заблокирован
            var isBlocked = await _context.Blockings.AnyAsync(b =>
                (b.BlockerId == senderId && b.BlockedId == otherUserId) || // Я заблокировал его
                (b.BlockerId == otherUserId && b.BlockedId == senderId)    // Он заблокировал меня
            );

            if (isBlocked)
            {
                // Уведомляем ТОЛЬКО отправителя, что сообщение не отправлено
                await Clients.Caller.SendAsync("ReceiveError", "Сообщение не отправлено: один из пользователей заблокирован.");
                return;
            }

            // Г. Создаем и сохраняем сообщение в базу
            var newMessage = new Message
            {
                Text = text,
                CreatedAt = DateTime.Now,
                Read = false,
                MatchId = matchId,
                SenderId = senderId
            };

            await _context.Messages.AddAsync(newMessage);
            await _context.SaveChangesAsync();

            // Д. Отправляем сообщение ВСЕМ в группе чата, включая отправителя
            // Flutter-клиент должен слушать событие "ReceiveMessage"
            await Clients.Group($"match-{matchId}").SendAsync("ReceiveMessage", new
            {
                id = newMessage.Id,
                senderId = newMessage.SenderId,
                text = newMessage.Text,
                createdAt = newMessage.CreatedAt,
                read = newMessage.Read
            });

            // Опционально: можно добавить логику отправки Push-уведомления через FCM для otherUserId, если он не в сети.
        }
    }
}
