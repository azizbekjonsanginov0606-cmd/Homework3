// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
// void print_1_n(int a,int n)
// {
//   if (a == 0){
//     Console.WriteLine();
//     return;
//     }
//   else
//   {
//     Console.Write(n + " ");
//     print_1_n(a-1 ,n + 1);
//   }  
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int n=a-(a-1);
// print_1_n(a,n);
void print_1_n(int a)
{
    if (a == 0){
    return;
    }
  else
  {
    print_1_n(a -1);
    Console.Write(a + " ");
  }  
}
int a = Convert.ToInt32(Console.ReadLine());
print_1_n(a);
Console.WriteLine();