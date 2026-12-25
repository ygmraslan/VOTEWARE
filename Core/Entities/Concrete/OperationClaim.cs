using System.ComponentModel.DataAnnotations;

namespace Core.Entities.Concrete
{
    public class OperationClaim : IEntity
    {
        public const string Admin = "admin";

        public int Id { get; set; }

        [StringLength(50)]
        public string Name { get; set; } = "";
    }
}
