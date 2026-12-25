namespace Core.Utilities.Results
{
    public class ErrorDataResult<T> : DataResult<T>
    {
        public ErrorDataResult(string message, ErrorType error = ErrorType.Invalid) : base(default, error, message)
        {
        }
    }
}
