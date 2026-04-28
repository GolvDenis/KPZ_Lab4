using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Task5
{
    public class TextDocument
    {
        public string Text { get; private set; }

        public TextDocument(string text = "")
        {
            Text = text;
        }

        public void SetText(string text)
        {
            Text = text;
        }

        public void AppendText(string text)
        {
            Text += text;
        }

        public TextDocumentMemento Save()
        {
            return new TextDocumentMemento(Text);
        }

        public void Restore(TextDocumentMemento memento)
        {
            Text = memento.Text;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}
