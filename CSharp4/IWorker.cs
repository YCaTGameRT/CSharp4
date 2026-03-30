using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp4 {
    /*
    1. все поля и методы public
    2. нельзя объявить virtual или static
    3. нельзя создать экзэмпляр
    4. используется в множествено наследовании
    5. классы и структуры наследуемые от интерфейса должны реализовавать все поля и методы этого интерфейса
    6. при создании поля класса с типом интерфейса исходя из правила динамического польморфизма в него можно положить любой любой объект любого класса реализующего этот интерфейс
    */
    public interface IWorker {
        bool IsWorking { get; set; }
        string Position { get; }
        void Work();
    }
}
