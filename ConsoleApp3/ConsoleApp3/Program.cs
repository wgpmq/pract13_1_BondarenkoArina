using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            ArrayList list = new ArrayList();
            list.Add(4.5);
            list.Add(12);
            list.AddRange(new string[] { "Студент", "Петров" });

            ArrayList newList = new ArrayList();
            newList.Add("A");
            newList.Add("B");
            newList.Add("C");
            newList.Add("D");

           
            Console.Write("Введите индекс n1 для вставки новой коллекции: ");
            int n1 = int.Parse(Console.ReadLine());

           
            if (n1 < 0 || n1 > list.Count)
            {
                Console.WriteLine("Некорректный индекс!");
                return;
            }

            list.InsertRange(n1, newList);

            
            Console.Write("Введите количество элементов k для удаления: ");
            int k = int.Parse(Console.ReadLine());

            
            int p = n1 / 2;

           
            if (p >= 0 && p + k <= list.Count)
            {
                list.RemoveRange(p, k);
            }
            else
            {
                Console.WriteLine("невозможно удалить указанное количество элементов");
            }

           
            Console.WriteLine("\nновый список:");
            foreach (object item in list)
            {
                Console.WriteLine(item);
            }

            Console.ReadLine();
        }
    }
}
