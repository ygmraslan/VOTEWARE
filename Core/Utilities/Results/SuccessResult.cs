namespace Core.Utilities.Results
{
    public class SuccessResult : Result
    {
        public SuccessResult(string message) : base(ErrorType.None, message)
        {
        }
    }
}
