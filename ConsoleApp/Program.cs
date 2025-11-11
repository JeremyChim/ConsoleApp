Console.Write("输入第一个数：");
int num1 = int.Parse(Console.ReadLine());  // 转字符串为int

Console.Write("输入第二个数：");
int num2 = int.Parse(Console.ReadLine());

int sum = num1 + num2;
Console.WriteLine($"和是：{sum}");  // $"" 是字符串插值，C#6+特性

if (sum > 10)
{
    Console.WriteLine("大于10！");
}
else
{
    Console.WriteLine("小于等于10。");
}

Console.ReadKey();
