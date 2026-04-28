using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Task1
{
    public class LoginSupportHandler : SupportHandler
    {
        protected override bool CanHandle(SupportRequest request)
        {
            return request.Text == "1";
        }

        protected override void Process(SupportRequest request)
        {
            Console.WriteLine("Вас з'єднано з 1 рівнем підтримки: проблеми з входом / паролем.");
        }
    }
}
