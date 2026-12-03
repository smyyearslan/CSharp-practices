class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("number 1: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("number 2:");
            int num2 = Convert.ToInt32(Console.ReadLine());

            var result = num1/num2;

            Console.WriteLine(result);
        }
        
        catch (FormatException)
        {
            Console.WriteLine("enter the true numbers");
        }
        
        catch (DivideByZeroException)
        {
            Console.WriteLine("number 2 can not be zero");
        }

        catch(Exception ex)
        {
            Console.WriteLine("error");
            Console.WriteLine(ex.Message);
        }
    }
}
    