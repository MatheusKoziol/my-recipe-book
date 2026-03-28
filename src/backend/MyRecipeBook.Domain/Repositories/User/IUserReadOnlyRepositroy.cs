namespace MyRecipeBook.Domain.Repositories.User
{
    public interface IUserReadOnlyRepositroy
    {
        public Task<bool> ExistUserWithEmail(string email);
    }
}
