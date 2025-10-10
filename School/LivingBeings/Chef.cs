
using School.Contracts; 
namespace School.LivingBeings
{
    public class Chef : Human, ICanCook
    {
        public string Speciality { get; set; }
        public Chef(int id, string name, int age, string speciality)
            : base(id, name, age) 
        {
            this.Speciality = speciality;
        }

        public override void PerformRole()
        {
            Console.WriteLine($"{this.Name}, the chef, is responsible for preparing meals in the {this.Speciality} kitchen.");
        }

        public void PrepareMeal(string dishName)
        {
            Console.WriteLine($"{this.Name} is preparing the specialty dish: {dishName}.");
        }

        public void CheckInventory()
        {
            Console.WriteLine($"{this.Name} is checking the stock of ingredients.");
        }
    }
}