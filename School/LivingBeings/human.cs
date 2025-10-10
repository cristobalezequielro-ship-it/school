
namespace School.LivingBeings
{
    public abstract class Human
    {
        public int Id { get; } 
        public string Name { get; set; }
        public int Age { get; set; }

        protected Human(int id, string name, int age)
        {
            this.Id = id;
            this.Name = name;
            this.Age = age;
        }

        public abstract void PerformRole();

        public override string ToString()
        {
            return $"ID: {this.Id}, Name: {this.Name}, Age: {this.Age}";
        }
    }
}
