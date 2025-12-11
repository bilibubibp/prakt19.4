using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        LinkedList<string> playlist = new LinkedList<string>();

        playlist.AddLast("Песня 1 - Imagine Dragons");
        playlist.AddLast("Песня 2 - Queen");
        playlist.AddLast("Песня 3 - The Beatles");
        playlist.AddLast("Песня 4 - Nirvana");
        playlist.AddLast("Песня 5 - Linkin Park");

        LinkedListNode<string> currentNode = playlist.First;

        Console.WriteLine("Плейлист создан. Всего песен: " + playlist.Count);
        Console.WriteLine("\nНавигация по плейлисту:");
        Console.WriteLine("N - следующая песня");
        Console.WriteLine("P - предыдущая песня");
        Console.WriteLine("Q - выход");

        while (true)
        {
            Console.WriteLine($"\nСейчас играет: {currentNode.Value}");

            Console.Write("\nВведите команду: ");
            string command = Console.ReadLine().ToUpper();

            if (command == "Q")
                break;

            if (command == "N")
            {
                if (currentNode.Next != null)
                {
                    currentNode = currentNode.Next;
                    Console.WriteLine($"Переключили на: {currentNode.Value}");
                }
                else
                {
                    Console.WriteLine("Это последняя песня в плейлисте");
                }
            }
            else if (command == "P")
            {
                if (currentNode.Previous != null)
                {
                    currentNode = currentNode.Previous;
                    Console.WriteLine($"Переключили на: {currentNode.Value}");
                }
                else
                {
                    Console.WriteLine("Это первая песня в плейлисте");
                }
            }
            else
            {
                Console.WriteLine("Неизвестная команда");
            }
        }

        Console.WriteLine("\nВыход из плейлиста");
        Console.ReadLine();
    }
}