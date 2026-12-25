namespace Core.Utilities.Results
{
    public class DataResult<T> : Result, IDataResult<T>
    {
        public DataResult(T? data, ErrorType error, string message) : base(error, message)
        {
            Data = data;
        }

        public T? Data { get; }
    }
}
