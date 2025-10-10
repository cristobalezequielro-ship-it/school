namespace School.Contracts
{
    public interface ICanCook
    {
        void PrepareMeal(string dishName);
        void CheckInventory();
    }
}