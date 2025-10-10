
namespace School.LivingBeings
{
    public class Student : Human
    {
        public GradeLevel GradeLevel { get; set; }
        public Student(int id, string name, int age, GradeLevel gradeLevel)
            : base(id, name, age)
        {
            this.GradeLevel = gradeLevel;
        }
        public override void PerformRole()
        {
            Console.WriteLine($"{this.Name}, the student, is attending classes and studying in Grade Level: {this.GradeLevel}.");
        }
        public override string ToString()
        {
            return base.ToString() + $", Grade Level: {this.GradeLevel}";
        }
    }
}