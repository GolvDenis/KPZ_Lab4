using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Task5
{
    public class TextEditor
    {
        private readonly TextDocument _document;
        private readonly Stack<TextDocumentMemento> _history = new Stack<TextDocumentMemento>();

        public TextEditor()
        {
            _document = new TextDocument();
        }

        public void Write(string text)
        {
            _document.AppendText(text);
        }

        public void SetText(string text)
        {
            _document.SetText(text);
        }

        public void Save()
        {
            _history.Push(_document.Save());
            Console.WriteLine("Стан документа збережено.");
        }

        public void Undo()
        {
            if (_history.Count == 0)
            {
                Console.WriteLine("Немає збереженого стану для відміни.");
                return;
            }

            var memento = _history.Pop();
            _document.Restore(memento);
            Console.WriteLine("Зміни скасовано.");
        }

        public void Show()
        {
            Console.WriteLine($"Поточний текст: \"{_document}\"");
        }
    }

}
