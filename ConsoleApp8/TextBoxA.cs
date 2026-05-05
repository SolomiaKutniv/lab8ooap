using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    class TextBoxA : Component
    {
        public TextBoxA(IMediator mediator = null) : base(mediator) { }

        public override void Show()
        {
            Console.WriteLine("TextBoxA: " + Text);
        }
    }
}
