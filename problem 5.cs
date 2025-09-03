Console.Write("Enter a number: ");
int num = Convert.ToInt32(Console.ReadLine());
int sum = 0;
if (num < 0)
{
    num = -num;
    } while (num > 0)
    {
    int digit = num % 10;
    if (digit % 2 != 0)
    {
        sum += digit;
     }
        num /= 10;
    }
    Console.WriteLine($"Sum of odd digits is {sum}");