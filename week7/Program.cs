string hello = "Hello, World!";
string panic = "Do not panic!";


PrintStringFiveTimes(hello);
PrintStringFiveTimes(panic);
PrintStringFiveTimes("Kerli");



static void PrintStringFiveTimes(string someString)
{
	for (int i = 0;  i < 5;  i++)
	{
		Console.WriteLine(someString);
	}
}