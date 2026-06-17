using Authentication.Services;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    public class NoticeController : Controller
    {

        private readonly INoticeService _noticeService;

        public NoticeController(INoticeService noticeService)
        {
            _noticeService = noticeService;
        }

        public async Task<IActionResult> NoticeView()
        {
            var notices = await _noticeService.GetActiveNoticesAsync();
            return View(notices);
        }
    }
}
