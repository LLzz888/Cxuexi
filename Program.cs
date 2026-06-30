using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("请输入你的名字: ");
        string name = Console.ReadLine();

        Console.WriteLine($"你好, {name}! 欢迎学习 C#。");
        Console.WriteLine($"当前时间: {DateTime.Now}");

        // 计算一些数字
        int a = 10;
        int b = 20;
        int sum = a + b;
        Console.WriteLine($"{a} + {b} = {sum}");
    }
}
