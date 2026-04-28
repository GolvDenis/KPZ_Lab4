using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Task1
{
    public class SeniorSupportHandler : SupportHandler
    {
        protected override bool CanHandle(SupportRequest request)
        {
            return request.Text == "4";
        }

        protected override void Process(SupportRequest request)
        {
            Console.WriteLine("Вас з'єднано з 4 рівнем підтримки: старший спеціаліст.");
        }
    }

}
