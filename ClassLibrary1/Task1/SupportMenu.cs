using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Task1
{
    public class SupportMenu
    {
        private readonly SupportHandler _chain;

        public SupportMenu()
        {
            var login = new LoginSupportHandler();
            var network = new NetworkSupportHandler();
            var billing = new BillingSupportHandler();
            var senior = new SeniorSupportHandler();

            login.SetNext(network).SetNext(billing).SetNext(senior);
            _chain = login;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Система підтримки користувачів ===");
                Console.WriteLine("1 - Проблема з входом / паролем");
                Console.WriteLine("2 - Проблема з інтернетом / мережею");
                Console.WriteLine("3 - Питання по оплаті / тарифу");
                Console.WriteLine("4 - Складна проблема, старший спеціаліст");
                Console.Write("Оберіть номер потрібного рівня підтримки: ");

                string? input = Console.ReadLine();

                var request = new SupportRequest(input ?? "");
                bool handled = false;

                if (input == "1" || input == "2" || input == "3" || input == "4")
                {
                    _chain.Handle(request);
                    handled = true;
                }

                if (!handled)
                {
                    Console.WriteLine("Підходящий рівень підтримки не знайдено. Меню повторюється...");
                }
                else
                {
                    break;
                }
            }
        }
    }
}
