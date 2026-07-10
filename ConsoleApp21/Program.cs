using System;

namespace ConsoleApp21
{

    public delegate void Func(string str);


    public class MyClass
    {

        public MyClass(string str)
        {
        }


        public void Space(string str)
        {
            if (string.IsNullOrEmpty(str)) return;
            string result = string.Join("_", str.ToCharArray());
            Console.WriteLine(result);
        }


        public void Reverse(string str)
        {
            if (string.IsNullOrEmpty(str)) return;

            char[] charArray = str.ToCharArray();
            Array.Reverse(charArray);
            string result = new string(charArray);
            Console.WriteLine(result);
        }
    }


    public class Run
    {

        public void runFunc(Func del, string argument)
        {

            del?.Invoke(argument);
        }
    }

    class Program
    {
        public static void Main()
        {
            Console.WriteLine("Enter string");
            var str = Console.ReadLine();
            MyClass cls = new MyClass(str);

            Func funcDell = cls.Space;
            funcDell += cls.Reverse;
            Run run = new Run();
            run.runFunc(funcDell, str);
        }
    }
}

