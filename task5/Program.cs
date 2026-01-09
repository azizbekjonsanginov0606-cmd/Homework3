// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using System.Security.Cryptography;

int count(int a,int cnt=0)
{
    if (a == 0)
    {
        return 0;
    }
    else
    {
        return  1 + count(a/10);
    }
}
int a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(count(a));