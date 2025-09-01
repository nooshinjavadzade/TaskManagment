using Mapster;
using TaskManagment.DTO;
using TaskManagment.Models;

namespace TaskManagment.Mapping
{
    public class UserReadMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<User, ReadUserDto>();
        }
    }
}
