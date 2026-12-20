void addition() {
 Console.WriteLine("First Number:");
 int premier = int.Parse(Console.ReadLine());
 Console.WriteLine("Second Number:");
 int deuxieme = int.Parse(Console.ReadLine());
 Console.WriteLine(premier + deuxieme);
}
void subtraction() {
 Console.WriteLine("First Number:");
 int premier = int.Parse(Console.ReadLine());
 Console.WriteLine("Second Number:");
 int deuxieme = int.Parse(Console.ReadLine());
 Console.WriteLine(premier - deuxieme);
}
void multiplication() {
 Console.WriteLine("First Number:");
 int premier = int.Parse(Console.ReadLine());
 Console.WriteLine("Second Number:");
 int deuxieme = int.Parse(Console.ReadLine());
 Console.WriteLine(premier * deuxieme);
}
Console.WriteLine("=== 2-NUMBER CALCULATOR IN C# ===");
Console.WriteLine("1: Addition, 2: Subtraction, 3: Multiplication");
var @operator = Console.ReadLine();

if (@operator == "1")
{
    addition();
}
else if (@operator == "2")
{
    subtraction();
}
else if (@operator == "3")
{
    multiplication();
}
