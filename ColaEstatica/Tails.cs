using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColaEstatica
{
    class Tails
    {
        private int[] tail;
        private int front;
        private int final;
        private int size;

        public Tails(int size)
        {
            this.size = size;
            tail = new int[size];
            front = 0;
            final = -1;
        }

        public bool IsEmpy()
        {
            return final < front;
        }

        public bool IsFull()
        {
            return final == size - 1;
        }

        public void Enqueue(int value)
        {
            if (IsFull())
            {
                Console.WriteLine("The queue is empy");
            }
            else
            {
                tail[++final] = value;
                Console.WriteLine("inserted element: " + value);
            }
        }

        public void Dequeue()
        {
            if (IsEmpy())
            {
                Console.WriteLine("The queue is empy");
            }
            else
            {
                Console.WriteLine("Deleted item: " + tail[front++]);
            }
        }

        public void Show()
        {
            if (IsEmpy())
            {
                Console.WriteLine("The queue is empy");
            }
            else
            {
                Console.WriteLine("Elements of the queue:");
                for (int i = front; i <= final; i++)
                {
                    Console.WriteLine(tail[i]);
                }
            }
        }
    }
}
