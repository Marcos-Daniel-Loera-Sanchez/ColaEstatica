using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColaEstatica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tails tail = new Tails(5);

            tail.Enqueue(1);
            tail.Enqueue(2);
            tail.Enqueue(3);
            tail.Show();
            tail.Dequeue();
            tail.Show();
        }
    }
}
