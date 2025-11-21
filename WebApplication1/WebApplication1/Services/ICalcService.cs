namespace Backend1.Services
{
    public interface ICalcService
    {
        (int, int) GenerateNumbers();
        int Add(int a, int b);
        int Subtract(int a, int b);
        int Multiply(int a, int b);
        string Divide(int a, int b);
    }
}