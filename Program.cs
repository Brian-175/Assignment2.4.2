class Program
{
    static void Main(string[] args)
    {
        GreaterNumber.GNumberSeeker();
    }
}

class GreaterNumber
{
    
    public static void GNumberSeeker()
    {
        int[] numbers = new int[3];
        Console.WriteLine("Enter the 1st value:");
        numbers[0] = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the 2nd value:");
        numbers[1] = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the 3rd value:");
        numbers[2] = Convert.ToInt32(Console.ReadLine());
        int iteration = 0;
        int number = 0;
        for (int i = 0; i < numbers.Length; i++)
        {

            if (number <= numbers[i])
            {
                number = numbers[i];
                iteration = i + 1;
                Console.WriteLine(i);
            }
          
               
            
                    
        }
        switch (iteration)
        {
            case 1:
                Console.WriteLine($"The first number({number}) is the greatest among three");
                break;
            case 2:
                Console.WriteLine($"The second number({number}) is the greatest among three");
                break;
            case 3:
                Console.WriteLine($"The third number({number}) is the greatest among three");
                break;

        }
    }
}
