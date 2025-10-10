
using School.LivingBeings;

namespace School.Activity
{
    public class Club
    {
        private TypeClub clubType;
        public TypeClub ClubType
        {
            get { return clubType; }
        }

        public string Name { get; set; }
        public List<Human> ClubMembers { get; } = new List<Human>();

        public Club(TypeClub clubType, string name)
        {
            this.clubType = clubType;
            this.Name = name;
        }

        public bool AddMember(Human member)
        {
            if (member == null)
            {
                throw new ArgumentNullException(nameof(member), "El miembro no puede ser nulo.");
            }
            if (ClubMembers.Any(m => m.Id == member.Id))
            {
                Console.WriteLine($"Error: {member.Name} ya es miembro de {this.Name}.");
                return false;
            }

            this.ClubMembers.Add(member);
            Console.WriteLine($"Se agregó a {member.Name} al club {this.Name}.");
            return true;
        }

        public bool RemoveMember(int memberId)
        {
            var memberToRemove = ClubMembers.FirstOrDefault(m => m.Id == memberId);

            if (memberToRemove != null)
            {
                ClubMembers.Remove(memberToRemove);
                Console.WriteLine($"Se retiró a {memberToRemove.Name} del club {this.Name}.");
                return true;
            }
            return false;
        }
    }
}