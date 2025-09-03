Console.Write("Enter the base number: ");
double baseNumber = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter the exponent: ");
int exponent = Convert.ToInt32(Console.ReadLine());
double result = 1;
int i = 1;

 Console.WriteLine("Power of a number using do-while loop:");
do
{
    result *= baseNumber;
    i++;
} while (i <= exponent);
Console.WriteLine($"{baseNumber} raised to the power of {exponent} is {result}");
