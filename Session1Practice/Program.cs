namespace Session1Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Program to Print an Output and Take an Input from the User
            /*
            Console.WriteLine("Hello, To Spark to Code");

            Console.Write("Please Enter Your Name: ");
            String UserName = Console.ReadLine();

            Console.Write("Please Enter Your Age: ");
            int UserAge = int.Parse(Console.ReadLine()); // To convert the string value to int 

            Console.Write("Please Enter Your Salary: ");
            float UserSalary = float.Parse(Console.ReadLine());

            Console.WriteLine("Welcome " + UserName + " To Spark to Code.\nYour are "
                + UserAge + " Years old.\nAnd " + "Your Salary is " + UserSalary);
            */

            //////////////////////////////////////////////////////////////////////////////////////

            // Program that uses the Arithmetic and Logical Operators
            
            Console.Write("Enter the First Number: ");
            float n1 = float.Parse(Console.ReadLine());

            Console.Write("Enter the Second Number: ");
            float n2 = float.Parse(Console.ReadLine());

            float AdditionResult = n1 + n2;
            float SubtractionResult = n1 - n2;
            float MultiplicationResult = n1 * n2;
            float DivisionResult = n1 / n2;
            float RemainderResult = n1 % n2;
           
            bool ComparisonResult = n1 >= n2;
            bool AndResult = (10 < 5) && (2 > 3);

            Console.WriteLine("Addition Result = " + AdditionResult);
            Console.WriteLine("Subtraction Result = " + SubtractionResult);
            Console.WriteLine("Multiplication Result = " + MultiplicationResult);
            Console.WriteLine("Division Result = " + DivisionResult);
            Console.WriteLine("Remainder Result = " + RemainderResult);

            Console.WriteLine("Comparison Result = " + ComparisonResult);
            Console.WriteLine("And Result = " + AndResult);
            


        }
    }
}
