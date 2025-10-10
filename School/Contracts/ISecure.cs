namespace School.Contracts
{
    public interface ISecure
    {
        void Patrol();
        bool CheckID(string name, string ID);
    }
}