namespace AccountingSystem.Exceptions.BadRequest
{
    public class IdParametersBadRequestException : BadRequestException
    {
        public IdParametersBadRequestException() : base("Invalid ID parameter.")
        {
        }
    }
}
