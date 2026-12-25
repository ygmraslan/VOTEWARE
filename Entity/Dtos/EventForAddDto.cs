namespace Entities.Dtos
{
    public class EventForAddDto : EventForUpdateDto
    {
        /// <summary>Boş bırakılan satırlar yok sayılır.</summary>
        public List<DateTime?> Dates { get; set; } = [];
    }
}
