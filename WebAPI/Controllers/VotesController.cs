using Business.Abstract;
using Entities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Authorize]
    public class VotesController : ApiControllerBase
    {
        private readonly IVoteService _voteService;

        public VotesController(IVoteService voteService)
        {
            _voteService = voteService;
        }

        [HttpPost("save")]
        public IActionResult Save(VotesForSaveDto dto)
        {
            return Respond(_voteService.Save(dto, CurrentUser));
        }

        [HttpDelete("delete")]
        public IActionResult Delete(int eventId)
        {
            return Respond(_voteService.Delete(eventId, CurrentUser));
        }
    }
}
