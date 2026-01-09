// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
void print_n_1(int a)
{
    if (a == 0){
    return;
    }
  else
  {
    Console.Write(a + " ");
    print_n_1(a -1);
  }  
}
int a = Convert.ToInt32(Console.ReadLine());
print_n_1(a);
Console.WriteLine();