namespace Application.Common.Exceptions
{
    public class ValidationException : ApplicationException
    {
        public object Errors { get; set; } = new List<string>();

        public ValidationException(object errors)
        {
            Errors = errors;
        }
    }
}
