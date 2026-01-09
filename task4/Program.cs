// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
void space(int a)
{
    if (a == 0){
        return;
        }
    else
    {
        space(a/10);
        Console.Write(a%10 + " ");
    }
}
int a = Convert.ToInt32(Console.ReadLine());
space(a);
Console.WriteLine();