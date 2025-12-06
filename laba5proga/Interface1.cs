using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba5proga
{
    public interface ISortStrategy
    {
        List<int> Sort(List<int> data);
        string GetStrategyName();
    }
    // Интерфейс наблюдателя
    public interface IObserver
    {
        void Update(IEvent e);
        string GetObserverName();
    }

    // Интерфейс события
    public interface IEvent
    {
        string EventType { get; }
        object Data { get; }
        DateTime Timestamp { get; }
    }
    public interface IHandler
    {
        IHandler SetNext(IHandler handler);
        object Handle(Request request);
        string GetHandlerName();
    }
}
