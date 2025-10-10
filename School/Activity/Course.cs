
namespace School.Activity
{
    public enum CourseCategory
    {
        General = 0,
        Ciencias = 1,
        Humanidades = 2,
        Artes = 3,
        Tecnologia = 4
    }
    public class Course
    {
        public int CourseId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; } 
        public CourseCategory Category { get; set; }
        public int MaxStudents { get; set; }
        public Course(int courseId, string name, string code, CourseCategory category, int maxStudents)
        {
            this.CourseId = courseId;
            this.Name = name;
            this.Code = code;
            this.Category = category;
            this.MaxStudents = maxStudents;
        }
    }
}