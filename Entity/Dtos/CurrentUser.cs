namespace Entities.Dtos
{
    /// <summary>İşlemi yapan, giriş yapmış kullanıcı.</summary>
    public record CurrentUser(int UserID, bool IsAdmin)
    {
        public bool CanManage(int ownerId) => IsAdmin || UserID == ownerId;
    }
}
