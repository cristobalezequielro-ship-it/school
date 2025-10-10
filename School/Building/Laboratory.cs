
namespace School.Building
{
    public class Laboratory
    {
        public string SubjectArea { get; set; }
        public int Capacity { get; set; }
        public bool HasSpecialEquipment { get; set; }

        public Laboratory(string subjectArea, int capacity, bool hasSpecialEquipment)
        {
            this.SubjectArea = subjectArea;
            this.Capacity = capacity;
            this.HasSpecialEquipment = hasSpecialEquipment;
        }

        public void ScheduleTest(string testName, string teacherName)
        {
            Console.WriteLine($"El laboratorio de {this.SubjectArea} ha agendado la prueba: {testName} con el Prof. {teacherName}.");
        }

        public void CheckEquipmentStatus()
        {
            if (this.HasSpecialEquipment)
            {
                Console.WriteLine($"Estado del equipo: El laboratorio de {this.SubjectArea} tiene equipo especializado y está listo.");
            }
            else
            {
                Console.WriteLine($"Estado del equipo: El laboratorio de {this.SubjectArea} tiene solo equipo básico.");
            }
        }
    }
}
