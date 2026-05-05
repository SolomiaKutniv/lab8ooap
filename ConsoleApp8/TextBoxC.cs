using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    class TextBoxC : Component
    {
        public TextBoxC(IMediator mediator = null) : base(mediator) { }

        public override void Show()
        {
            Console.WriteLine("TextBoxC: " + Text);
        }
    }
}
