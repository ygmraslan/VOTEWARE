using Business.Abstract;
using Entities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MvcUI.Controllers
{
    public class EventsController : UiControllerBase
    {
        private readonly IEventService _eventService;
        private readonly IDateService _dateService;
        private readonly IVoteService _voteService;

        public EventsController(IEventService eventService, IDateService dateService, IVoteService voteService)
        {
            _eventService = eventService;
            _dateService = dateService;
            _voteService = voteService;
        }

        [HttpGet]
        public IActionResult Index(string? search, int page = 1)
        {
            ViewData["Search"] = search;
            return View(_eventService.GetList(search, null, page).Data);
        }

        [Authorize]
        [HttpGet]
        public IActionResult Mine(int page = 1)
        {
            ViewData["Mine"] = true;
            return View("Index", _eventService.GetList(null, CurrentUser.UserID, page).Data);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var result = _eventService.GetById(id, OptionalUser);
            if (!result.Success) return NotFound();

            ViewData["CanManage"] = OptionalUser?.CanManage(result.Data!.OwnerID) ?? false;
            ViewData["UserID"] = OptionalUser?.UserID;
            return View(result.Data);
        }

        [Authorize]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new EventForAddDto());
        }

        [Authorize]
        [HttpPost]
        public IActionResult Create(EventForAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = _eventService.Add(dto, CurrentUser);
                if (result.Success) return Finish(result, "Details", new { id = result.Data });
                ModelState.AddModelError(string.Empty, result.Message);
            }
            return View(dto);
        }

        [Authorize]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var detail = LoadForEdit(id, out var error);
            return detail == null
                ? error!
                : View(new EventForUpdateDto { EventName = detail.EventName, Description = detail.Description, Deadline = detail.Deadline });
        }

        [Authorize]
        [HttpPost]
        public IActionResult Edit(int id, EventForUpdateDto dto)
        {
            if (LoadForEdit(id, out var error) == null) return error!;
            if (ModelState.IsValid)
            {
                var result = _eventService.Update(id, dto, CurrentUser);
                if (result.Success) return Finish(result, "Details", new { id });
                ModelState.AddModelError(string.Empty, result.Message);
            }
            return View(dto);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            return Finish(_eventService.Delete(id, CurrentUser), "Index");
        }

        [Authorize]
        [HttpPost]
        public IActionResult AddDate(DateForAddDto dto)
        {
            if (ModelState.IsValid) return Finish(_dateService.Add(dto, CurrentUser), "Edit", new { id = dto.EventID });

            TempData["Error"] = "Choose a valid date.";
            return RedirectToAction("Edit", new { id = dto.EventID });
        }

        [Authorize]
        [HttpPost]
        public IActionResult DeleteDate(int id, int eventId)
        {
            return Finish(_dateService.Delete(id, CurrentUser), "Edit", new { id = eventId });
        }

        [Authorize]
        [HttpPost]
        public IActionResult Vote(VotesForSaveDto dto)
        {
            if (ModelState.IsValid) return Finish(_voteService.Save(dto, CurrentUser), "Details", new { id = dto.EventID });

            TempData["Error"] = Business.Contants.Messages.VoteIncomplete;
            return RedirectToAction("Details", new { id = dto.EventID });
        }

        [Authorize]
        [HttpPost]
        public IActionResult DeleteVote(int id)
        {
            return Finish(_voteService.Delete(id, CurrentUser), "Details", new { id });
        }

        // Düzenleme sayfası tarihleri de gösterdiği için ayrıntının tamamı yüklenir
        private EventDetailDto? LoadForEdit(int id, out IActionResult? error)
        {
            var detail = _eventService.GetById(id, CurrentUser).Data;
            error = detail == null ? NotFound()
                : CurrentUser.CanManage(detail.OwnerID) ? null
                : StatusCode(StatusCodes.Status403Forbidden);

            ViewData["Event"] = detail;
            return error == null ? detail : null;
        }
    }
}
