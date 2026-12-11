
using System.Collections.ObjectModel;
using Latypova_Alina_BAI24_ToDo.Models;

namespace Latypova_Alina_BAI24_ToDo.Services
{
    public interface ITaskService
    {
        ObservableCollection<TaskItem> Tasks { get; }

        TaskItem? GetById(int id);

        void Add(TaskItem task);

        void Update(TaskItem task);

        void Delete(int id);
    }
}
