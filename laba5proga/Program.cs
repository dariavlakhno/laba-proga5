using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba5proga
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ЛАБОРАТОРНАЯ РАБОТА: ПОВЕДЕНЧЕСКИЕ ПАТТЕРНЫ ПРОЕКТИРОВАНИЯ ===\n");

            // Демонстрация паттерна "Стратегия"
            DemonstrateStrategyPattern();

            // Демонстрация паттерна "Наблюдатель"
            DemonstrateObserverPattern();

            // Демонстрация паттерна "Цепочка обязанностей"
            DemonstrateChainOfResponsibilityPattern();

            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ ЗАВЕРШЕНА ===");
            Console.ReadKey();
        }

        static void DemonstrateStrategyPattern()
        {
            Console.WriteLine("\n1. ДЕМОНСТРАЦИЯ ПАТТЕРНА 'СТРАТЕГИЯ':");
            Console.WriteLine("======================================\n");

            var data = new List<int> { 5, 2, 8, 1, 9, 3, 7, 4, 6 };
            var sorter = new Sorter(new BubbleSortStrategy());

            // Используем первую стратегию
            sorter.ExecuteSort(data);

            // Меняем стратегию
            sorter.SetStrategy(new QuickSortStrategy());
            sorter.ExecuteSort(data);

            // Создаем другой набор данных для сортировки
            var data2 = new List<int> { 10, 15, 3, 8, 20, 1, 25 };
            Console.WriteLine("\nДемонстрация с другими данными:");
            sorter.SetStrategy(new BubbleSortStrategy());
            sorter.ExecuteSort(data2);

            sorter.SetStrategy(new QuickSortStrategy());
            sorter.ExecuteSort(data2);
        }

        static void DemonstrateObserverPattern()
        {
            Console.WriteLine("\n\n2. ДЕМОНСТРАЦИЯ ПАТТЕРНА 'НАБЛЮДАТЕЛЬ':");
            Console.WriteLine("=========================================\n");

            // Создаем метеостанцию и наблюдателей
            var weatherStation = new WeatherStation();
            var tempDisplay = new TemperatureDisplay();
            var pressureDisplay = new PressureDisplay();
            var logger = new Logger();

            // Подписываем наблюдателей
            Console.WriteLine("\n--- ПРОЦЕСС ПОДПИСКИ ---");
            weatherStation.Subscribe(tempDisplay);
            weatherStation.Subscribe(pressureDisplay);
            weatherStation.Subscribe(logger);

            // Изменяем состояние (отправляем события)
            Console.WriteLine("\n--- ОТПРАВКА СОБЫТИЙ ---");
            weatherStation.Temperature = 25.5;
            weatherStation.Pressure = 1013.2;
            weatherStation.Temperature = 26.0; // Изменение менее 0.1 - событие не отправляется
            weatherStation.Temperature = 26.5;
            weatherStation.Pressure = 1012.8;

            // Демонстрация отписки
            Console.WriteLine("\n--- ОТПИСКА НАБЛЮДАТЕЛЯ ---");
            weatherStation.Unsubscribe(logger);

            Console.WriteLine("\n--- СОБЫТИЯ ПОСЛЕ ОТПИСКИ ---");
            weatherStation.Temperature = 27.0;
        }

        static void DemonstrateChainOfResponsibilityPattern()
        {
            Console.WriteLine("\n\n3. ДЕМОНСТРАЦИЯ ПАТТЕРНА 'ЦЕПОЧКА ОБЯЗАННОСТЕЙ':");
            Console.WriteLine("===================================================\n");

            // Создаем цепочку обработчиков
            var highPriorityHandler = new HighPriorityHandler();
            var mediumPriorityHandler = new MediumPriorityHandler();
            var lowPriorityHandler = new LowPriorityHandler();

            Console.WriteLine("--- ДИНАМИЧЕСКОЕ КОНСТРУИРОВАНИЕ ЦЕПОЧКИ ---");

            // Способ 1: Построение цепочки последовательно
            highPriorityHandler
                .SetNext(mediumPriorityHandler)
                .SetNext(lowPriorityHandler);

            var processor = new RequestProcessor(highPriorityHandler);

            // Обрабатываем запросы с разными приоритетами
            var requests = new List<Request>
            {
                new Request { Type = "DataRequest", Data = "Получить данные пользователя", Priority = 1 },
                new Request { Type = "LogRequest", Data = "Записать лог", Priority = 3 },
                new Request { Type = "Calculation", Data = "Выполнить расчет", Priority = 2 },
                new Request { Type = "Unknown", Data = "Неизвестный запрос", Priority = 4 }
            };
            foreach (var request in requests)
            {
                processor.ProcessRequest(request);
            }
            // Демонстрация изменения цепочки динамически
            Console.WriteLine("\n--- ИЗМЕНЕНИЕ ЦЕПОЧКИ ДИНАМИЧЕСКИ ---");
            // Создаем новую цепочку без обработчика среднего приоритета
            var newHighPriorityHandler = new HighPriorityHandler();
            var newLowPriorityHandler = new LowPriorityHandler();

            newHighPriorityHandler.SetNext(newLowPriorityHandler);

            var newProcessor = new RequestProcessor(newHighPriorityHandler);
            newProcessor.ProcessRequest(new Request
            {
                Type = "Test",
                Data = "Тестовый запрос среднего приоритета",
                Priority = 2
            });
        }
    }
}
