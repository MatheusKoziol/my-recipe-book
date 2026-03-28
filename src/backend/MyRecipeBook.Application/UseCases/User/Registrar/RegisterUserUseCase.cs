using Mapster;
using MyRecipeBook.Application.Services.Criptografia;
using MyRecipeBook.Communcation.Responses;
using MyRecipeBook.Communcation.Resquests;
using MyRecipeBook.Domain.Repositories.User;
using MyRecipeBook.Exceptions;
using MyRecipeBook.Exceptions.ExceptionsBase;
using MyRecipeBook.Infrastructure.Repositories;

namespace MyRecipeBook.Application.UseCases.User.Registrar
{
    public class RegisterUserUseCase: IRegisterUseCase
    {

        private readonly IUserWriteOnlyRepositroy _writeOnlyRepositroy;
        private readonly IUserReadOnlyRepositroy _readOnlyRepositroy;
        private readonly PasswordEncripter _passwordEncripter;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterUserUseCase(
            IUserWriteOnlyRepositroy writeOnlyRepositroy,
            IUserReadOnlyRepositroy readOnlyRepositroy,
            PasswordEncripter passwordEncripter,
            IUnitOfWork unitOfWork)
        {
            _writeOnlyRepositroy = writeOnlyRepositroy;
            _readOnlyRepositroy = readOnlyRepositroy;
            _passwordEncripter = passwordEncripter;
            _unitOfWork = unitOfWork;
        }


        public async Task<ResponseRegisterUserJson> Execute(RequestRegisterUserJson request)
        {
            await Validate(request);
            var user = request.Adapt<Domain.Entities.User>();

            user.Password = _passwordEncripter.Encrypt(request.Password);

            await _writeOnlyRepositroy.Add(user);

            await _unitOfWork.Commit();

            return new ResponseRegisterUserJson
            {
                Name = request.Name
            };
        }


        private async Task Validate(RequestRegisterUserJson request)
        {
            var validator = new RegisterUserValidator();

            var result = validator.Validate(request);

            var emailExist = await _readOnlyRepositroy.ExistUserWithEmail(request.Email);

            if (emailExist) 
            {
                result.Errors.Add(new FluentValidation.Results.ValidationFailure(string.Empty, ResourceMessagesException.EMAIL_ALREADY_REGISTERED));
            }


            if (result.IsValid == false)
            {
                var errorMessages =  result.Errors.Select(e => e.ErrorMessage).ToList();

                throw new ErroOnValidationException(errorMessages);
            }

        }
    }
}
