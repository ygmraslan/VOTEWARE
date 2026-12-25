namespace Core.Utilities.Results
{
    public class Result : IResult
    {
        public Result(ErrorType error, string message)
        {
            Error = error;
            Message = message;
        }

        public bool Success => Error == ErrorType.None;
        public string Message { get; }
        public ErrorType Error { get; }
    }
}
