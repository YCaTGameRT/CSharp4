using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp4 {
    public interface IManager {
        IWorker this[string position] { get; }
        List<IWorker> Workers { get; set; }
        void Organize();
        void Control();
    }
}
