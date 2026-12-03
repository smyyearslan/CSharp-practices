class Program
{
    static void password_control(string password)
    {
        if(password.Length < 8 || password.Length > 10)
        {
            throw new Exception("The password should be 8-10 character");
        }
        if (!password.Any(char.IsDigit))
        {
            throw new Exception("The password should contain number");
        }
    }
    static void Main(string[] args)
    {
        Console.WriteLine("password:");
        string password = Console.ReadLine();

        try
        {
            password_control(password);
            Console.WriteLine("password created");
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

}