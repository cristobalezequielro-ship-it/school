
namespace School.Building
{
    public class Library
    {
        public int MaxCapacity { get; set; }
        public int CurrentOccupants { get; set; }

        public Library(int maxCapacity)
        {
            this.MaxCapacity = maxCapacity;
        }

        public void CheckOutBook(string title)
        {
            Console.WriteLine($"Procesando préstamo del libro: {title}.");
        }
    }
}
