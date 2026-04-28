using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Task5
{
    public sealed class TextDocumentMemento
    {
        public string Text { get; }

        public TextDocumentMemento(string text)
        {
            Text = text;
        }
    }

}
