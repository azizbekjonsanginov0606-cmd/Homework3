// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
void PrintEven(int start, int end)
{
    if (start > end) return;
    if (start % 2 == 0)
        Console.Write(start + " ");

    PrintEven(start + 1, end);
}
void PrintOdd(int start, int end)
{
    if (start > end)
        return;
    if (start % 2 != 0)
        Console.Write(start + " ");

    PrintOdd(start + 1, end);
}
int start = Convert.ToInt32(Console.ReadLine());
int end = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"All even numbers from {start} to {end} are :");
PrintEven(start, end);

Console.WriteLine();

Console.WriteLine($"All odd numbers from {start} to {end} are :");
PrintOdd(start, end);
Console.WriteLine();