
using System.Collections.ObjectModel;
using Latypova_Alina_BAI24_ToDo.Models;

namespace Latypova_Alina_BAI24_ToDo.Services
{
    public class InMemoryTaskService : ITaskService
    {
        private readonly object _lock = new();

        public ObservableCollection<TaskItem> Tasks { get; } = new()
        {
            new TaskItem
            {
                Id = 1,
                Title = "Подготовить лабораторную работу",
                Description = "Выполнить практическое задание по Blazor",
                DueDate = DateTime.Today.AddDays(2),
                IsCompleted = false
            },
            new TaskItem
            {
                Id = 2,
                Title = "Изучить C#",
                Description = "Повторить основы языка программирования",
                DueDate = DateTime.Today.AddDays(5),
                IsCompleted = false
            },
            new TaskItem
            {
                Id = 3,
                Title = "Сдать отчёт",
                Description = "Подготовить и отправить отчёт преподавателю",
                DueDate = DateTime.Today,
                IsCompleted = true
            }
        };

        public TaskItem? GetById(int id)
        {
            lock (_lock)
            {
                return Tasks.FirstOrDefault(t => t.Id == id);
            }
        }

        public void Add(TaskItem task)
        {
            lock (_lock)
            {
                task.Id = Tasks.Any() ? Tasks.Max(t => t.Id) + 1 : 1;
                Tasks.Add(task);
            }
        }



        public void Update(TaskItem task)
        {
            lock (_lock)
            {
                var existingTask = Tasks.FirstOrDefault(t => t.Id == task.Id);

                if (existingTask != null)
                {
                    existingTask.Title = task.Title;
                    existingTask.Description = task.Description;
                    existingTask.DueDate = task.DueDate;
                    existingTask.IsCompleted = task.IsCompleted;
                }
            }
        }


        public void Delete(int id)
        {
            lock (_lock)
            {
                var task = Tasks.FirstOrDefault(t => t.Id == id);

                if (task != null)
                {
                    Tasks.Remove(task);
                }
            }
        }
    }
}
