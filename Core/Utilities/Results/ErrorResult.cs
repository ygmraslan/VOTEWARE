namespace Core.Utilities.Results
{
    public class ErrorResult : Result
    {
        public ErrorResult(string message, ErrorType error = ErrorType.Invalid) : base(error, message)
        {
        }
    }
}
