using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        // ✅ Department instead of Course
        [Required]
        public string Department { get; set; } = string.Empty;

        [Display(Name = "Enrollment Year")]
        public int EnrollmentYear { get; set; } = DateTime.Now.Year;

        [Display(Name = "Roll Number")]
        public string RollNumber { get; set; } = string.Empty;

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        [Display(Name = "Profile Photo")]
        public string? PhotoPath { get; set; }

        // ✅ Student login credentials
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }

        // ✅ Address info
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        // Navigation properties
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Fee> Fees { get; set; } = new List<Fee>();
    }
}