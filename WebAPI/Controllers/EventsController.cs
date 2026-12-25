using Business.Abstract;
using Entities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    public class EventsController : ApiControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet("getall")]
        [ProducesResponseType<EventPageDto>(StatusCodes.Status200OK)]
        public IActionResult GetList(string? search, int page = 1)
        {
            return Respond(_eventService.GetList(search, null, page));
        }

        [HttpGet("getbyId")]
        [ProducesResponseType<EventDetailDto>(StatusCodes.Status200OK)]
        public IActionResult GetById(int eventId)
        {
            return Respond(_eventService.GetById(eventId, OptionalUser));
        }

        [Authorize]
        [HttpPost("add")]
        public IActionResult Add(EventForAddDto dto)
        {
            var result = _eventService.Add(dto, CurrentUser);
            return result.Success ? Ok(new { EventID = result.Data, result.Message }) : Fail(result);
        }

        [Authorize]
        [HttpPut("update")]
        public IActionResult Update(int eventId, EventForUpdateDto dto)
        {
            return Respond(_eventService.Update(eventId, dto, CurrentUser));
        }

        [Authorize]
        [HttpDelete("delete")]
        public IActionResult Delete(int eventId)
        {
            return Respond(_eventService.Delete(eventId, CurrentUser));
        }
    }
}
