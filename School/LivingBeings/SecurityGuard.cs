
using School.Contracts;
namespace School.LivingBeings
{
    public class SecurityGuard : Human, ISecure
    {
        public string AssignedZone { get; set; }

        public SecurityGuard(int id, string name, int age, string assignedZone)
            : base(id, name, age)
        {
            this.AssignedZone = assignedZone;
        }

        public override void PerformRole()
        {
            Console.WriteLine($"{this.Name}, the security guard, is monitoring the area: {this.AssignedZone}.");
        }

        public void Patrol()
        {
            Console.WriteLine($"{this.Name} is starting the patrol route in the assigned zone.");
        }

        public bool CheckID(string name, string ID)
        {
            Console.WriteLine($"{this.Name} verifies the ID for {name}.");
            return true;
        }
    }
}