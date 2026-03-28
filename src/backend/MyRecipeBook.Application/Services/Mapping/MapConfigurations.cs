using Mapster;
using MyRecipeBook.Communcation.Resquests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyRecipeBook.Application.Services.Mapping
{
    public class MapConfigurations
    {
        public static void Configure()
        {
            TypeAdapterConfig<RequestRegisterUserJson, Domain.Entities.User>.NewConfig()
                .Ignore(dest => dest.Password);
        }
    }
}
