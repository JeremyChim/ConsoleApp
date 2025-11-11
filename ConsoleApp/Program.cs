using System;  // 必须加：Console来自这里

// 类定义
public class Person
{
    public string Name;  // 简单字段（非属性），避开null检查

    public void SayHello()
    {
        Console.WriteLine("Hi, I'm " + Name);  // 输出问候
    }
}

// 主程序类
class Program
{
    static void Main(string[] args)
    {
        // 创建对象并初始化
        Person p = new Person();
        p.Name = "小明";  // 手动设值
        p.SayHello();    // 调用方法：输出 Hi, I'm 小明

        Console.WriteLine("程序结束，按任意键退出...");
        Console.ReadKey();  // 暂停
    }
}