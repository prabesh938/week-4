public class ParameterDemo
{
    public void Increase(ref int number)
    {
        number = number + 10;
    }
    public void GetFullName(out string fullname)
    {
        fullname = "Pujan Basnet";
    }

    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}