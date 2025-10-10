using System;

namespace School.Building
{
    public class Lounge
    {
        public int SeatingCapacity { get; set; }
        public bool HasVendingMachines { get; set; }

        public Lounge(int seatingCapacity, bool hasVendingMachines)
        {
            this.SeatingCapacity = seatingCapacity;
            this.HasVendingMachines = hasVendingMachines;
        }

        public void OccupySpace(string personName)
        {
            Console.WriteLine($"{personName} está ocupando un asiento en la sala de estar.");
        }
    }
}