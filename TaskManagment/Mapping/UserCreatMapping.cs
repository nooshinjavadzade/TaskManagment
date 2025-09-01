using Mapster;
using TaskManagment.DTO;
using TaskManagment.Models;

namespace TaskManagment.Mapping
{
    public class UserCreatMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CreatUserDto, User>();
        }
    }
}
