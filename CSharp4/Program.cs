namespace CSharp4 {
    internal class Program {
        public IWorker Resercher { get; set; }
        static void Main(string[] args) {
            var tl = new TeamLead { Workers = new List<IWorker> {
                    new QA { IsWorking = false },
                    new QA { IsWorking = false },
                    new QA { IsWorking = false },
                    new QA { IsWorking = false },
                    new DevOps { IsWorking = true },
                    new DevOps { IsWorking = true },
                    new DevOps { IsWorking = false }
            }};
            tl.Work();
            tl.Organize();
            tl.Control();
            Console.Write(tl["QA"].Position + "\n");
            Console.WriteLine("Hello, World!");
            //IEnumerable, IEnumerator
        }
    }
}
