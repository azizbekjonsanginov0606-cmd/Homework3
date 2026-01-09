// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
int Summa(int a)
{
  if (a == 0) return a;
  else
  {
    return a + Summa(a-1);
  }  
}
int a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(Summa(a));