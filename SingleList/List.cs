using System;

using System;

namespace SingleList
{
    class List
    {
        private Node head;
        private Node tail;

        public List()
        {
            head = null;
            tail = null;
        }

        public bool IsEmpty()
        {
            return head == null;
        }

        public void InsertFront(object data)
        {
            head = new Node(data, head);

            if (tail == null)
                tail = head;
        }

        public void InsertEnd(object data)
        {
            Node newNode = new Node(data, null);

            if (IsEmpty())
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                tail = newNode;
            }
        }

        public object RemoveFront()
        {
            if (IsEmpty())
                return null;

            object value = head.Element;
            head = head.Next;

            if (head == null)
                tail = null;

            return value;
        }

        public object RemoveEnd()
        {
            if (IsEmpty())
                return null;

            object value = tail.Element;

            if (head == tail)
            {
                head = null;
                tail = null;
            }
            else
            {
                Node current = head;
                while (current.Next != tail)
                {
                    current = current.Next;
                }

                tail = current;
                tail.Next = null;
            }

            return value;
        }

        public void Display()
        {
            Node current = head;

            while (current != null)
            {
                Console.WriteLine(current.Element);
                current = current.Next;
            }

            Console.WriteLine();
        }
    }
}
