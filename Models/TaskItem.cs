using System.ComponentModel.DataAnnotations;

namespace Latypova_Alina_BAI24_ToDo.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название задачи")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Название должно содержать от 2 до 100 символов")]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите срок выполнения")]
        public DateTime DueDate { get; set; } = DateTime.Today;

        public bool IsCompleted { get; set; } = false;
    }
}
