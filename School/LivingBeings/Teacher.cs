
using School.Contracts;
namespace School.LivingBeings
{
    public class Teacher : Human, ICanTeach
    {
        public string Subject { get; set; }

        public Teacher(int id, string name, int age, string subject)
            : base(id, name, age)
        {
            this.Subject = subject;
        }

        public override void PerformRole()
        {
            Console.WriteLine($"{this.Name}, the teacher, is preparing to teach {this.Subject}.");
        }

        public void ImpartKnowledge(string courseName)
        {
            Console.WriteLine($"{this.Name} is leading the discussion for the course: {courseName}.");
        }

        public override string ToString()
        {
            return base.ToString() + $", Subject: {this.Subject}";
        }
    }
}