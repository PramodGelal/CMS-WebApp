using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Authentication.Services;
using Authentication.Models;

namespace Authentication.Controllers
{
    public class NoticeController : Controller
    {
        private readonly INoticeService _noticeService;
        private readonly UserManager<IdentityUser> _userManager;

        public NoticeController(INoticeService noticeService, UserManager<IdentityUser> userManager)
        {
            _noticeService = noticeService;
            _userManager = userManager;
        }


        [HttpPost]
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Notice notice)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                await _noticeService.CreateNoticeAsync(notice, userId!);

                return Json(new
                {
                    notice.Id,
                    notice.Title,
                    notice.Category,
                    notice.Content,
                    notice.ExpiresAt,
                    notice.IsActive,
                    notice.CreatedAt,
                    createdByName = User.Identity!.Name
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message,
                    inner = ex.InnerException?.Message,
                    inner2 = ex.InnerException?.InnerException?.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] Notice notice)
        {
            var userId = _userManager.GetUserId(User);
            await _noticeService.UpdateNoticeAsync(notice, userId!);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            await _noticeService.DeleteNoticeAsync(id);
            return Json(new { success = true });
        }

        //View 
        public async Task<IActionResult> NoticeView()
        {
            var notices = await _noticeService.GetAllNoticesAsync();
            return View(notices);
        }
    }
}