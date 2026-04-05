using System;
using System.Collections.Generic;

class Program5
{
    static void Main()
    {
        Queue<string> queue = new Queue<string>();

        queue.Enqueue("Report.pdf");
        queue.Enqueue("Invoice.pdf");
        queue.Enqueue("Letter.docx");
        queue.Enqueue("Resume.pdf");
        queue.Enqueue("Photo.jpg");

        Console.WriteLine(string.Join(", ", queue));
        Console.WriteLine(queue.Count);

        Console.WriteLine(queue.Peek());

        while (queue.Count > 0)
        {
            Console.WriteLine("Printing: " + queue.Dequeue());
        }

        bool result = queue.TryDequeue(out string doc);
        Console.WriteLine(result);
    }
}