namespace Core.Utilities.Results
{
    public interface IDataResult<out T> : IResult
    {
        /// <summary>İşlem başarısızsa boştur.</summary>
        T? Data { get; }
    }
}
