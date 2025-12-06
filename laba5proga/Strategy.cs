using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba5proga
{
    // Конкретная стратегия 1: Пузырьковая сортировка
    public class BubbleSortStrategy : ISortStrategy
    {
        public List<int> Sort(List<int> data)
        {
            Console.WriteLine("Применяем пузырьковую сортировку...");
            var result = new List<int>(data);

            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = 0; j < result.Count - i - 1; j++)
                {
                    if (result[j] > result[j + 1])
                    {
                        int temp = result[j];
                        result[j] = result[j + 1];
                        result[j + 1] = temp;
                    }
                }
            }

            return result;
        }

        public string GetStrategyName() => "Пузырьковая сортировка";
    }

    // Конкретная стратегия 2: Быстрая сортировка
    public class QuickSortStrategy : ISortStrategy
    {
        public List<int> Sort(List<int> data)
        {
            Console.WriteLine("Применяем быструю сортировку...");
            var result = new List<int>(data);
            QuickSort(result, 0, result.Count - 1);
            return result;
        }

        private void QuickSort(List<int> arr, int left, int right)
        {
            if (left < right)
            {
                int pivot = Partition(arr, left, right);
                QuickSort(arr, left, pivot - 1);
                QuickSort(arr, pivot + 1, right);
            }
        }

        private int Partition(List<int> arr, int left, int right)
        {
            int pivot = arr[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (arr[j] <= pivot)
                {
                    i++;
                    Swap(arr, i, j);
                }
            }

            Swap(arr, i + 1, right);
            return i + 1;
        }

        private void Swap(List<int> arr, int i, int j)
        {
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        public string GetStrategyName() => "Быстрая сортировка";
    }

    // Контекст, использующий стратегию
    public class Sorter
    {
        private ISortStrategy _strategy;

        public Sorter(ISortStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(ISortStrategy strategy)
        {
            _strategy = strategy;
        }

        public List<int> ExecuteSort(List<int> data)
        {
            Console.WriteLine($"\nИспользуем стратегию: {_strategy.GetStrategyName()}");
            Console.WriteLine($"Исходные данные: [{string.Join(", ", data)}]");

            var result = _strategy.Sort(data);

            Console.WriteLine($"Результат: [{string.Join(", ", result)}]");
            return result;
        }
    }
}
