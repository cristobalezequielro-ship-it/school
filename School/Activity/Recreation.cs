using System;

namespace School.Activity
{
    public class Recreation
    {
        public string Name { get; set; }
        public string Purpose { get; set; }

        public Recreation(string name, string purpose)
        {
            this.Name = name;
            this.Purpose = purpose;
        }

        public void StartActivity()
        {
            Console.WriteLine($"Iniciando actividad de recreación: {this.Name} (Propósito: {this.Purpose}).");
        }
    }
}