namespace MyRecipeBook.Infrastructure.Repositories
{
    public interface IUnitOfWork
    {
        public Task Commit();
    }
}
