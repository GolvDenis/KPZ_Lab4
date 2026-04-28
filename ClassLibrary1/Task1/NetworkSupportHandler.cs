using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Task1
{
    public class NetworkSupportHandler : SupportHandler
    {
        protected override bool CanHandle(SupportRequest request)
        {
            return request.Text == "2";
        }

        protected override void Process(SupportRequest request)
        {
            Console.WriteLine("Вас з'єднано з 2 рівнем підтримки: проблеми з інтернетом / мережею.");
        }
    }
}
