using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    class ConcreteMediator : IMediator
    {
        public TextBoxA a;
        public TextBoxB b;
        public TextBoxC c;
        public TextBoxD d;

        public void Notify(Component sender, string text)
        {
            if (sender == a)
                reactOnA(text);
            else if (sender == b)
                reactOnB(text);
            else if (sender == c)
                reactOnC(text);
            else if (sender == d)
                reactOnD(text);
        }

        public void reactOnA(string text)
        {
            if (b != null) b.Text = text;
            if (c != null) c.Text = text;
            if (d != null) d.Text = text;
        }

        public void reactOnB(string text)
        {
            if (a != null) a.Text = text;
            if (c != null) c.Text = text;
            if (d != null) d.Text = text;
        }

        public void reactOnC(string text)
        {
            if (a != null) a.Text = text;
            if (b != null) b.Text = text;
            if (d != null) d.Text = text;
        }

        public void reactOnD(string text)
        {
            if (a != null) a.Text = text;
            if (b != null) b.Text = text;
            if (c != null) c.Text = text;
        }
    }
}
