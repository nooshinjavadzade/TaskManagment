using Mapster;
using TaskManagment.DTO;
using TaskManagment.Models;

namespace TaskManagment.Mapping
{
    public class UserNameUpdate : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<UpdateUserNameDto, User>()
                .Map(dest => dest.Name, src => src.UserName);
        }
    }
}
