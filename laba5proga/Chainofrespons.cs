using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba5proga
{
    // Базовый класс обработчика
    public abstract class AbstractHandler : IHandler
    {
        private IHandler _nextHandler;

        public IHandler SetNext(IHandler handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public virtual object Handle(Request request)
        {
            if (_nextHandler != null)
            {
                return _nextHandler.Handle(request);
            }
            else
            {
                Console.WriteLine("Запрос не может быть обработан.");
                return null;
            }
        }

        public abstract string GetHandlerName();
    }

    // Класс запроса
    public class Request
    {
        public string Type { get; set; }
        public string Data { get; set; }
        public int Priority { get; set; } // 1-высокий, 2-средний, 3-низкий
    }

    // Конкретные обработчики
    public class HighPriorityHandler : AbstractHandler
    {
        public override object Handle(Request request)
        {
            if (request.Priority == 1)
            {
                Console.WriteLine($"[{GetHandlerName()}] Обрабатываю запрос высокого приоритета");
                Console.WriteLine($"  Тип: {request.Type}, Данные: {request.Data}");
                return $"Запрос обработан {GetHandlerName()}";
            }
            else
            {
                Console.WriteLine($"[{GetHandlerName()}] Пропускаю запрос (не мой приоритет)");
                return base.Handle(request);
            }
        }

        public override string GetHandlerName() => "Обработчик высокого приоритета";
    }

    public class MediumPriorityHandler : AbstractHandler
    {
        public override object Handle(Request request)
        {
            if (request.Priority == 2)
            {
                Console.WriteLine($"[{GetHandlerName()}] Обрабатываю запрос среднего приоритета");
                Console.WriteLine($"  Тип: {request.Type}, Данные: {request.Data}");
                return $"Запрос обработан {GetHandlerName()}";
            }
            else
            {
                Console.WriteLine($"[{GetHandlerName()}] Пропускаю запрос (не мой приоритет)");
                return base.Handle(request);
            }
        }

        public override string GetHandlerName() => "Обработчик среднего приоритета";
    }

    public class LowPriorityHandler : AbstractHandler
    {
        public override object Handle(Request request)
        {
            if (request.Priority == 3)
            {
                Console.WriteLine($"[{GetHandlerName()}] Обрабатываю запрос низкого приоритета");
                Console.WriteLine($"  Тип: {request.Type}, Данные: {request.Data}");
                return $"Запрос обработан {GetHandlerName()}";
            }
            else
            {
                Console.WriteLine($"[{GetHandlerName()}] Пропускаю запрос (не мой приоритет)");
                return base.Handle(request);
            }
        }

        public override string GetHandlerName() => "Обработчик низкого приоритета";
    }

    // Клиентский код для работы с цепочкой
    public class RequestProcessor
    {
        private IHandler _handlerChain;

        public RequestProcessor(IHandler handlerChain)
        {
            _handlerChain = handlerChain;
        }

        public void ProcessRequest(Request request)
        {
            Console.WriteLine($"\nОбработка запроса:");
            Console.WriteLine($"Тип: {request.Type}, Данные: {request.Data}, Приоритет: {request.Priority}");

            var result = _handlerChain.Handle(request);

            if (result != null)
            {
                Console.WriteLine($"Результат: {result}");
            }
        }
    }
}
