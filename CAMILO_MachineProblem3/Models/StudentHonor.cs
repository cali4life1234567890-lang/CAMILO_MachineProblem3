namespace CAMILO_MachineProblem3.Models
{
    public class StudentHonors
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Grade { get; set; }
        public string Honor { get; set; }

        public static string CalculateHonor(int grade)
        {
            if (grade >= 98)
                return "Summa Cum Laude";
            else if (grade >= 95)
                return "Magna Cum Laude";
            else if (grade >= 90)
                return "Cum Laude";
            else
                return "";
        }
    }
}
