using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp4 {
    public class QA : IWorker {
        public bool IsWorking { get; set; }
        public string Position { get; } = "QA";
        public void Work() {
            IsWorking = true;
            Console.Write("QA is working\n");
        }
    }
}
