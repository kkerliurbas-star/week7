using System.ComponentModel;

int a = 5;
int b = 6;


Add(a, b);
Add(10, 100);
Add(56583, 658686);

Multyply(a, b);
Multyply(10, 100);
Multyply(56583, 658686);

static void Add(int x, int y)
{
	Console.WriteLine($"{x} + {y} = {x + y}");
}

static void Multyply(int x, int y)
{
	Console.WriteLine($"{x} * {y} = {x * y}");
}

static void Substract(int x, int y) //x - y
{
	//your code
}
static void Divide(int x, int y) //x / y
{
	//your code
}