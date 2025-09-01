using Mapster;
using TaskManagment.DTO;
using TaskManagment.Models;

namespace TaskManagment.Mapping
{
    public class TaskStatuseUpdate : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<UpdateTaskStatusDto , Taskk>()
                .Map(dest => dest.IsCompleted, src => src.Success);
        }
    }
}
