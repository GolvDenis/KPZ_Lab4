using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Task2
{
    public class CommandCentre
    {
        private readonly List<Runway> _runways = new List<Runway>();
        private readonly Dictionary<Runway, Aircraft> _busyRunways = new Dictionary<Runway, Aircraft>();

        public CommandCentre(IEnumerable<Runway> runways)
        {
            _runways.AddRange(runways);
        }

        public void RequestLanding(Aircraft aircraft)
        {
            var freeRunway = _runways.FirstOrDefault(r => !_busyRunways.ContainsKey(r));

            if (freeRunway == null)
            {
                Console.WriteLine($"No free runway for aircraft {aircraft.Name}.");
                return;
            }

            _busyRunways[freeRunway] = aircraft;
            Console.WriteLine($"Aircraft {aircraft.Name} has landed.");
            freeRunway.HighLightRed();
        }

        public void RequestTakeOff(Aircraft aircraft)
        {
            var runway = _busyRunways.FirstOrDefault(x => x.Value == aircraft).Key;

            if (runway == null)
            {
                Console.WriteLine($"Aircraft {aircraft.Name} is not on any runway.");
                return;
            }

            _busyRunways.Remove(runway);
            Console.WriteLine($"Aircraft {aircraft.Name} has taken off.");
            runway.HighLightGreen();
        }
    }

}
