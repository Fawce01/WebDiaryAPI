using System.ComponentModel.DataAnnotations;

namespace WebDiaryAPI.Models
{
    public class DiaryEntry
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = String.Empty;
        [Required]
        public string Content { get; set; } = String.Empty;
        [Required]
        public DateTime Created { get; set; } = DateTime.Now;
    }
}
