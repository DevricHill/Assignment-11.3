

namespace Assignment_11._3.Dtos
{
    public record CreateFoodRequest(string Name, string Department, int Quantity, DateOnly? TimeExpiring);
}
