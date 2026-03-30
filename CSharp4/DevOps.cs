using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp4 {
    public class DevOps : IWorker {
        public bool IsWorking { get; set; }
        public string Position { get; } = "DevOps";
        public void Work() {
            IsWorking = true;
            Console.Write("DevOps is working\n");
        }
    }
}
