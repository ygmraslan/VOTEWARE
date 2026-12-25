using Business.Abstract;
using Entities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Authorize]
    public class DatesController : ApiControllerBase
    {
        private readonly IDateService _dateService;

        public DatesController(IDateService dateService)
        {
            _dateService = dateService;
        }

        [HttpPost("add")]
        public IActionResult Add(DateForAddDto dto)
        {
            return Respond(_dateService.Add(dto, CurrentUser));
        }

        [HttpDelete("delete")]
        public IActionResult Delete(int dateId)
        {
            return Respond(_dateService.Delete(dateId, CurrentUser));
        }
    }
}
