using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Task1
{
    public abstract class SupportHandler
    {
        protected SupportHandler? NextHandler;

        public SupportHandler SetNext(SupportHandler next)
        {
            NextHandler = next;
            return next;
        }

        public void Handle(SupportRequest request)
        {
            if (CanHandle(request))
            {
                Process(request);
                return;
            }

            if (NextHandler != null)
            {
                NextHandler.Handle(request);
            }
        }
        protected abstract bool CanHandle(SupportRequest request);
        protected abstract void Process(SupportRequest request);
    }
}
