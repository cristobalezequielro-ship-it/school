
using School.LivingBeings;
using School.Activity;
namespace School
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- PRUEBA FINAL DEL PROYECTO ESCUELA ---");
            int nextId = 100; 
            GradeLevel initialGrade = (GradeLevel)0;
            TypeClub sportClubType = (TypeClub)2; 
            Student alicia = new Student(nextId++, "Alicia Torres", 18, initialGrade);
            Teacher profe = new Teacher(nextId++, "Dr. Smith", 45, "Matemáticas");
            Club clubFutbol = new Club(sportClubType, "Club de Fútbol");
            Console.WriteLine("\n[A] DETALLES DE PERSONAS (Herencia)");
            Console.WriteLine(alicia.ToString()); 
            Console.WriteLine(profe.ToString()); 

            Console.WriteLine("\n[B] EJECUCIÓN DE ROLES (Abstracción)");
            alicia.PerformRole();
            profe.PerformRole();
            profe.ImpartKnowledge("Cálculo"); 

            Console.WriteLine("\n[C] GESTIÓN DE CLUBES");
            clubFutbol.AddMember(alicia); 

            clubFutbol.AddMember(profe);

            Console.WriteLine("\n--- Prueba Finalizada con Éxito ---");
        }
    }
}