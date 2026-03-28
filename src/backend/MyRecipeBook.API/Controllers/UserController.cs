using Microsoft.AspNetCore.Mvc;
using MyRecipeBook.Communcation.Resquests;
using MyRecipeBook.Communcation.Responses;
using MyRecipeBook.Application.UseCases.User.Registrar;

namespace MyRecipeBook.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisterUserJson), StatusCodes.Status201Created)]
        public async Task<IActionResult> Register(
            [FromServices] IRegisterUseCase useCase,
            [FromBody] RequestRegisterUserJson request)
        {

            var result = await useCase.Execute(request);

            return Created(string.Empty, result);
        }

    }
}
