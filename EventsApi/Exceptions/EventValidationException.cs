namespace EventsApi.Exceptions
{
    public class EventValidationException : Exception
    {
        public IDictionary<string, string[]> Errors { get; }

        public EventValidationException(IDictionary<string, string[]> errors)
            : base("One or more validation errors occurred.")
        {
            Errors = errors;
        }
    }
}
