
namespace School.Building
{
    public class DiningRoom
    {
        public int TableCount { get; set; }

        public DiningRoom(int tableCount)
        {
            this.TableCount = tableCount;
        }

        public void ServeLunch()
        {
            Console.WriteLine($"Serviendo almuerzo en el comedor ({this.TableCount} mesas disponibles).");
        }
    }
}