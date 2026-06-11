using ApiForMeetly.Interfaces;
using ApiForMeetly.Requests;
using ApiForMeetly.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiForMeetly.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }



        [HttpPost]
        [Route("RegUser")]
        public async Task<IActionResult> RegUser([FromBody] RegUserModel newUser)
        {
            return await _userService.RegUserAsync(newUser);
        }

        [HttpPost]
        [Route("AuthUser")]
        public async Task<IActionResult> AuthUser([FromBody] AuthUserModel loginData)
        {
            return await _userService.AuthUserAsync(loginData);
        }

        [HttpGet]
        [Route("GetUserById/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            return await _userService.GetUserByIdAsync(id);
        }

        [HttpPost("UploadAvatar/{userId}")]
        public async Task<IActionResult> UploadAvatar(int userId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { status = false, message = "Файл не выбран" });
            }

            // 1. Создаем папку wwwroot/avatars
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "avatars");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // 2. Генерируем уникальное имя файла
            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // 3. Сохраняем физический файл картинки на жесткий диск
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 4. Генерируем URL (Замени порт 5184 на свой, если нужно)
            var avatarUrl = $"http://localhost:5184/avatars/{uniqueFileName}";

            // 5. Вызываем ГОТОВЫЙ метод из UserService, чтобы записать URL в базу!
            var result = await _userService.AddAvatarAsync(userId, avatarUrl);

            return result;
        }

        [HttpDelete]
        [Route("DeleteAvatar/{id}")]
        public async Task<IActionResult> DeleteAvatar(int id)
        {
            return await _userService.DeleteAvatarAsync(id);
        }

        [HttpGet]
        [Route("GetUserAvatars/{userId}")]
        public async Task<IActionResult> GetUserAvatars(int userId)
        {
            return await _userService.GetUserAvatarsAsync(userId);
        }

        [HttpPut]
        [Route("UpdateUser/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserModel data)
        {
            return await _userService.UpdateUserAsync(id, data);
        }

        [HttpDelete]
        [Route("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            return await _userService.DeleteUserAsync(id);
        }
        
        [HttpGet]
        [Route("GetCities")]
        public async Task<IActionResult> GetCities()
        {
            return await _userService.GetCitiesAsync();
        }
        
        [HttpGet]
        [Route("GetGenderPreferences")]
        public async Task<IActionResult> GetGenderPreferences()
        {
            return await _userService.GetGenderPreferencesAsync();
        }
        
        [HttpGet]
        [Route("GetEducations")]
        public async Task<IActionResult> GetEducations()
        {
            return await _userService.GetEducationsAsync();
        }
    }
}
