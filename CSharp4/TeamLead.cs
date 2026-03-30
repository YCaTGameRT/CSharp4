using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp4 {
    public class TeamLead : IManager, IWorker/*, IEnumerable<TeamLead>*/ {
        public IWorker this[string position] {
            get { return Workers.FirstOrDefault(w => w.Position == position); }
        }
        public List<IWorker> Workers { get; set; }
        public bool IsWorking { get; set; }
        public string Position { get; } = "TeamLead";
        public void Work() {
            IsWorking = true;
            Console.Write("TeamLead is working\n");
        }
        public void Organize() {
            foreach (var item in Workers) {
                item.Work();
            }
        }
        public void Control() {
            foreach (var item in Workers) {
                Console.Write(item.Position + "\n");
            }
        }
        /*
        IEnumerator IEnumerable.GetEnumerator() {
            return Workers.GetEnumerator();
        }
        */
    }
}
