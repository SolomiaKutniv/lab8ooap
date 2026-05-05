using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    abstract class Component
    {
        protected IMediator mediator;
        public string Text { get; set; }

        public Component(IMediator mediator = null)
        {
            this.mediator = mediator;
        }

        public void SetMediator(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public void Input(string text)
        {
            Text = text;
            mediator.Notify(this, text);
        }

        public abstract void Show();
    }
}
