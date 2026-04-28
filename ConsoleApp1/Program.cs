using ClassLibrary1.Task1;
using ClassLibrary1.Task2;
using ClassLibrary1.Task5;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Завдання 1 ===");
        var menu = new SupportMenu();
        menu.Run();

        Console.WriteLine();

        Console.WriteLine("=== Завдання 2 ===");
        var runway1 = new Runway();
        var runway2 = new Runway();
        var commandCentre = new CommandCentre(new[] { runway1, runway2 });

        var aircraft1 = new Aircraft("Boeing-737", commandCentre);
        var aircraft2 = new Aircraft("Airbus-A320", commandCentre);
        var aircraft3 = new Aircraft("Cessna-172", commandCentre);

        aircraft1.Land();
        aircraft2.Land();
        aircraft3.Land();

        Console.WriteLine();

        aircraft1.TakeOff();
        aircraft3.Land();

        Console.WriteLine();

        Console.WriteLine("=== Завдання 5 ===");
        var editor = new TextEditor();

        editor.SetText("Привіт");
        editor.Show();

        editor.Save();

        editor.Write(", світ!");
        editor.Show();

        editor.Save();

        editor.Write(" Це нове речення.");
        editor.Show();

        editor.Undo();
        editor.Show();

        editor.Undo();
        editor.Show();

        editor.Undo();
    }
}