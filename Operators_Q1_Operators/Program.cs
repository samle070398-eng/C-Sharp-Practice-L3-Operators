int num1 = 10;
int num2 = 5;
int num3 = 20;
int num4 = 30;

//1
int sum = num1 + num2;
System.Console.WriteLine($"The sum of {num1} and {num2} is {sum}.");
//2
int minus = num1 - num2;
System.Console.WriteLine($"The minus between {num1} and {num2} is {minus}.");
//3
int multiply = num1 * num2;
System.Console.WriteLine($"The multiply of {num1} and {num2} is {multiply}.");
//4
int divide = num1 / num2;
System.Console.WriteLine($"The divide of {num1} and {num2} is {divide}.");
//5
int modulus = num1 % num2;
System.Console.WriteLine($"The modulus of {num1} and {num2} is {modulus}.");
//6
int square = num1 * num1;
System.Console.WriteLine($"The square of {num1} is {square}.");
//7
int average = (num1 + num2) / 2;
System.Console.WriteLine($"The average of {num1} and {num2} is {average}.");
//8
int averageThree = (num1 + num3 + num4) / 3;
System.Console.WriteLine($"The average of {num1}, {num3} and {num4} is {averageThree}.");
//9
double Celsius = 20;
double Fahrenheit = (Celsius * 9 / 5) + 32;
System.Console.WriteLine($"{Celsius}°C is equal to {Fahrenheit}°F.");
//10
double length = 10;
double width = 5;
double area = length * width;
System.Console.WriteLine($"The area of a rectangle with length {length} and width {width} is {area}.");
//11
double radius = 5;
double pi = 3.14;
double volume = (4/3) * pi * radius * radius * radius;
System.Console.WriteLine($"The volume of a sphere with radius {radius} is {volume}.");
//12
int num = 5;
int loopMultiply = 1;
for (int i = 1; i <= num; i++)
{
    loopMultiply *= i;
}
System.Console.WriteLine($"The factorial of {num} is {loopMultiply}.");
//13
double principal = 1000;
double rate = 0.05;
int time = 5;
double A = principal * System.Math.Pow((1 + rate), time);
System.Console.WriteLine($"The compound interest after {time} years is {A}.");
//14
double a = 1; double b = 5; double c =6; double x = -b / (2*a);
double quadraticEquation = (a*x)*a + b*x + c;
System.Console.WriteLine($"The quadratic equation is {quadraticEquation}.");
//15
int n = 8;
int fibonacci1 = 0, fibonacci2 = 1, fibonacciNext;
System.Console.Write("Fibonacci Series: ");
for (int i = 0; i < n; i++)
{
    if (i <= 1)
        fibonacciNext = i;
    else
    {
        fibonacciNext = fibonacci1 + fibonacci2;
        fibonacci1 = fibonacci2;
        fibonacci2 = fibonacciNext;
    }
    System.Console.Write(fibonacciNext + " ");
}
//16
int firstTerm = 3;
int commonDifference = 2;
int termNumber = 5;
int nthTerm = firstTerm + (termNumber - 1) * commonDifference;
System.Console.WriteLine($"\nThe {termNumber}th term of the arithmetic progression is {nthTerm}.");

