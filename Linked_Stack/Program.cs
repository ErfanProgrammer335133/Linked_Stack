using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linked_Stack
{
    class Program
    {
        public class Node
        {
            private object value;
            private Node previous;

            public Node(object value, Node previous)
            {
                this.value = value;
                this.previous = previous;
            }

            public object Value => this.value;
            public Node Previous => this.previous;
        }

        public class Stack
        {
            private Node head;
            public Stack() 
            {
                head = null;
            }

            public void Push(object x)
            {
                if(head == null)
                {
                    head = new Node(x, null);
                    return;
                }
                Node p = new Node(x, head);
                head = p;
            }

            public object Pop()
            {
                if (head == null)
                    return null;
                Node p = head;
                head = head.Previous;
                return p.Value;
            }

            public Node Search(object value)
            {
                Node p = head;
                while (p != null && !p.Value.Equals(value))
                    p = p.Previous;
                return p;
            }
            public void Print()
            {
                if(head == null)
                {
                    Console.WriteLine("Stack is empty.");
                    return;
                }
                Node p = head;
                while(p != null)
                {
                    Console.Write($"{p.Value}\t");
                    p = p.Previous;
                }
            }

            public bool IsEmpty => head == null;
            public Node Top => head;
        }
        static void Main(string[] args)
        {
            Stack stack = new Stack();
            stack.Push(25);
            stack.Push(35);
            stack.Push(78);
            Node x = stack.Search(35);
            Console.WriteLine($"Value = {x.Value}\tPrevious = {x.Previous.Value}");
        }
    }
}
