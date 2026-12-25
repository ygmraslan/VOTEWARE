using Core.Utilities.Results;
using Entities.Dtos;

namespace Business.Abstract
{
    public interface IEventService
    {
        IDataResult<EventPageDto> GetList(string? search, int? ownerId, int page);
        IDataResult<EventDetailDto> GetById(int eventId, CurrentUser? currentUser);

        /// <summary>Yeni etkinliğin numarasını döndürür.</summary>
        IDataResult<int> Add(EventForAddDto dto, CurrentUser currentUser);
        IResult Update(int eventId, EventForUpdateDto dto, CurrentUser currentUser);
        IResult Delete(int eventId, CurrentUser currentUser);
    }
}
