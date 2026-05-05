using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConcreteMediator mediator = new ConcreteMediator();

            mediator.a = new TextBoxA(mediator);
            mediator.b = new TextBoxB(mediator);
            mediator.c = new TextBoxC(mediator);
            mediator.d = new TextBoxD(mediator);

            while (true)
            {
                Console.WriteLine("\nВибери TextBox (A/B/C/D) або exit:");
                string choice = Console.ReadLine();

                if (choice == "exit")
                    break;

                Console.WriteLine("Введіть текст:");
                string input = Console.ReadLine();

                switch (choice.ToUpper())
                {
                    case "A": mediator.a.Input(input); break;
                    case "B": mediator.b.Input(input); break;
                    case "C": mediator.c.Input(input); break;
                    case "D": mediator.d.Input(input); break;
                }

                Console.WriteLine("\nСтан всіх компонентів:");
                mediator.a.Show();
                mediator.b.Show();
                mediator.c.Show();
                mediator.d.Show();
            }

            Console.ReadKey();
        }
    }
}
