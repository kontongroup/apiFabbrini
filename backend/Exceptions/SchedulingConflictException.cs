namespace backend.Exceptions
{
    public class SchedulingConflictException : Exception
    {
        public SchedulingConflictException(string message) : base(message)
        {
        }
    }
}