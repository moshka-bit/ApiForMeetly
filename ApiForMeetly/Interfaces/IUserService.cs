using ApiForMeetly.Requests;
using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Interfaces
{
    public interface IUserService
    {
        // публичные
        Task<IActionResult> RegUserAsync(RegUserModel newUser); // регистрация
        Task<IActionResult> AuthUserAsync(AuthUserModel loginData); // авторизация

        // основные
        Task<IActionResult> GetUserByIdAsync(int userId); // получить пользователя
        Task<IActionResult> UpdateUserAsync(int userId, UpdateUserModel updateData); // обновить профиль
        Task<IActionResult> DeleteUserAsync(int userId); // удалить аккаунт

        // аватар
        Task<IActionResult> AddAvatarAsync(int userId, string avatarUrl); // добавить аватар
        Task<IActionResult> DeleteAvatarAsync(int avatarId); // удалить аватар
        Task<IActionResult> GetUserAvatarsAsync(int userId); // получить все фото пользователя
        
        // города
        Task<IActionResult> GetCitiesAsync();
        
        // предпочтения пола
        Task<IActionResult> GetGenderPreferencesAsync();
        
        // образование
        Task<IActionResult> GetEducationsAsync();
    }
}
