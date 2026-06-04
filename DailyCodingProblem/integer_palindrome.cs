/* Write a program that checks whether an integer is a palindrome. For example, 121 is a palindrome, as well as 888. 678 is not a palindrome. Do not convert the integer into a string. */

int x = 121;
int original = x;
int reverse = 0;

while(original > 0)
{
    int remainder = original%10;
    reverse = reverse*10 + remainder;
    original /=10;
}

if (reverse == original)
{
    Console.WriteLine($"{x} Number is palindrome");
}
else
{
    Console.WriteLine($"{x} Not a palindrome");
}