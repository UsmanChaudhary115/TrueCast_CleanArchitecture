using System.ComponentModel.DataAnnotations;
namespace Core.Entities
{
    public class FeedbackModel
    {
        [Key]
        public int FeedbackID { get; set; }
        public string? Name { get; set; }
        public string? Feedback { get; set; }
    }
}
