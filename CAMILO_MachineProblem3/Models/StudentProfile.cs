namespace CAMILO_MachineProblem3.Models
{
    using System.ComponentModel.DataAnnotations;

    public class StudentProfile
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Course is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Only letters and spaces allowed")]
        public string Course { get; set; }

        [Required(ErrorMessage = "Grade is required")]
        [Range(75, 99, ErrorMessage = "Grade must be between 75 and 99")]
        public double Grade { get; set; }

        public string GetHonor()
        {
            if (Grade >= 97) return "Summa Cum Laude";
            if (Grade >= 94) return "Magna Cum Laude";
            if (Grade >= 90) return "Cum Laude";
            return "No honor";
        }
    }
}
