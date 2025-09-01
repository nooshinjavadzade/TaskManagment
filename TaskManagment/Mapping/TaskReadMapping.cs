using Mapster;
using TaskManagment.DTO;
using TaskManagment.Models;

namespace TaskManagment.Mapping
{
    public class TaskReadMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Taskk, ReadTaskDto>()
                .Map(dest => dest.TaskOwnerName, src => src.User.Name);
        }
    }
}
