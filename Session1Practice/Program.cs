namespace Session1Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Program to Print an Output and Take an Input from the User
            
            Console.WriteLine("Hello, To Spark to Code");

            Console.Write("Please Enter Your Name: ");
            String UserName = Console.ReadLine();

            Console.Write("Please Enter Your Age: ");
            int UserAge = int.Parse(Console.ReadLine()); // To convert the string value to int 

            Console.Write("Please Enter Your Salary: ");
            float UserSalary = float.Parse(Console.ReadLine());

            Console.WriteLine("Welcome " + UserName + " To Spark to Code.\nYour are "
                + UserAge + " Years old.\nAnd " + "Your Salary is " + UserSalary);
            

        }
    }
}
