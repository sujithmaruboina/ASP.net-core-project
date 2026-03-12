using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class Fee
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        [Required]
        [Display(Name = "Fee Type")]
        public string FeeType { get; set; } = string.Empty; // Tuition, Hostel, Exam, etc.

        [Required]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Paid Amount")]
        public decimal PaidAmount { get; set; } = 0;

        public decimal PendingAmount => TotalAmount - PaidAmount;

        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Is Paid")]
        public bool IsPaid { get; set; } = false;

        public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }
    }
}