using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    class TextBoxD : Component
    {
        public TextBoxD(IMediator mediator = null) : base(mediator) { }

        public override void Show()
        {
            Console.WriteLine("TextBoxD: " + Text);
        }
    }
}
