using Mapster;
using TaskManagment.DTO;
using TaskManagment.Models;

namespace TaskManagment.Mapping
{
    public class TaskCreatMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CreatTaskDto, Taskk>();
        }
    }
}
