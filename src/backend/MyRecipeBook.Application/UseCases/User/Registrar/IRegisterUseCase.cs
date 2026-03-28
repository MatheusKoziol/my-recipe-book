using MyRecipeBook.Communcation.Responses;
using MyRecipeBook.Communcation.Resquests;

namespace MyRecipeBook.Application.UseCases.User.Registrar
{
    public interface IRegisterUseCase
    {
        public Task<ResponseRegisterUserJson> Execute(RequestRegisterUserJson request);
    }
}
