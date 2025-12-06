using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba5proga
{
    // Конкретные типы событий
    public class TemperatureChangedEvent : IEvent
    {
        public string EventType => "TemperatureChanged";
        public object Data { get; }
        public DateTime Timestamp { get; }

        public TemperatureChangedEvent(double temperature)
        {
            Data = temperature;
            Timestamp = DateTime.Now;
        }
    }

    public class PressureChangedEvent : IEvent
    {
        public string EventType => "PressureChanged";
        public object Data { get; }
        public DateTime Timestamp { get; }

        public PressureChangedEvent(double pressure)
        {
            Data = pressure;
            Timestamp = DateTime.Now;
        }
    }

    // Конкретные наблюдатели
    public class TemperatureDisplay : IObserver
    {
        public string GetObserverName() => "Дисплей температуры";

        public void Update(IEvent e)
        {
            if (e is TemperatureChangedEvent tempEvent)
            {
                Console.WriteLine($"[{GetObserverName()}] Получено событие: {e.EventType}");
                Console.WriteLine($"  Температура изменилась: {tempEvent.Data}°C");
                Console.WriteLine($"  Время: {e.Timestamp:HH:mm:ss}");
            }
        }
    }

    public class PressureDisplay : IObserver
    {
        public string GetObserverName() => "Дисплей давления";

        public void Update(IEvent e)
        {
            if (e is PressureChangedEvent pressureEvent)
            {
                Console.WriteLine($"[{GetObserverName()}] Получено событие: {e.EventType}");
                Console.WriteLine($"  Давление изменилось: {pressureEvent.Data} hPa");
                Console.WriteLine($"  Время: {e.Timestamp:HH:mm:ss}");
            }
        }
    }

    public class Logger : IObserver
    {
        public string GetObserverName() => "Системный логгер";

        public void Update(IEvent e)
        {
            Console.WriteLine($"[{GetObserverName()}] Логирую событие: {e.EventType}");
            Console.WriteLine($"  Данные: {e.Data}, Время: {e.Timestamp:HH:mm:ss}");
        }
    }

    // Субъект (издатель)
    public class WeatherStation
    {
        private List<IObserver> _observers = new List<IObserver>();
        private double _temperature;
        private double _pressure;

        public double Temperature
        {
            get => _temperature;
            set
            {
                if (Math.Abs(_temperature - value) > 0.1)
                {
                    _temperature = value;
                    NotifyObservers(new TemperatureChangedEvent(value));
                }
            }
        }

        public double Pressure
        {
            get => _pressure;
            set
            {
                if (Math.Abs(_pressure - value) > 0.1)
                {
                    _pressure = value;
                    NotifyObservers(new PressureChangedEvent(value));
                }
            }
        }

        public void Subscribe(IObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
                Console.WriteLine($"\nПодписчик {observer.GetObserverName()} добавлен.");
            }
        }

        public void Unsubscribe(IObserver observer)
        {
            if (_observers.Contains(observer))
            {
                _observers.Remove(observer);
                Console.WriteLine($"\nПодписчик {observer.GetObserverName()} удален.");
            }
        }

        private void NotifyObservers(IEvent e)
        {
            Console.WriteLine($"\n[{DateTime.Now:HH:mm:ss}] Отправка события: {e.EventType}");
            foreach (var observer in _observers)
            {
                observer.Update(e);
            }
        }
    }
}
