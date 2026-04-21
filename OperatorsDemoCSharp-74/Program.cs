namespace OperatorsDemoCSharp_74;

class Program
{
    static void Main(string[] args)
    {
        //assignment operator
        int x = 5;

        x += 1;

        //Console.WriteLine(x);
        
        //arithmetic operators
        int add = 1 + 1;
        int subtract = 1 - 1;
        int multiply = 1 * 2;
        int divide = 2 / 2;
        int modulus = 2 % 2; //remainder after division

        //Console.WriteLine(modulus);

        int number = 4;

        bool isEven = number % 2 == 0;

        //Console.WriteLine(isEven);
        
        //unary operators

        int numOne = 3;
        int numTwo = ++numOne; // pre increment

        // Console.WriteLine(numOne);
        // Console.WriteLine(numTwo);

        numOne = 5;
        numTwo = numOne++; //post increment

        //Console.WriteLine(numOne);
       //Console.WriteLine(numTwo);
        

        int numThree = 10;
        //Console.WriteLine(--numThree); //pre decrement

        int numFour = 15;
        Console.WriteLine(numFour--); //post decrement
        Console.WriteLine(numFour);
        
        //relational operators
        bool isEqual = 9 == 5;
        bool isNotEqual = 9 != 5;
        bool greaterThan = 2 > 10;
        bool lessThan = 20 < 10;
        bool greaterThanOrEqual = 10 >= 10;
        bool lessThanOrEqual = 20 <= 10;
        
        //logical operators
        bool multiCheckOne = 5 == 5 && 8 == 7; //AND - both need to be true
        bool multiCheckTwo = 5 == 5 || 8 == 7; //OR - only one needs to be true
        
        //null coalescing operator
        int? potentialNullValue = 500;
        int fallBackValue = potentialNullValue ?? 100;
        Console.WriteLine(fallBackValue);
    }
}
