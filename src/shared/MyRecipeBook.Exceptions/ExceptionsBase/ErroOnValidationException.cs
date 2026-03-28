namespace MyRecipeBook.Exceptions.ExceptionsBase
{
    public class ErroOnValidationException : MyRecipeBookException
    {
        public IList<string> ErrorMessages { get; set; }

        public ErroOnValidationException(IList<string> errors)
        {
            ErrorMessages = errors;
        }
    }
}
