using System;

class Node {
    public object Data;
    public Node? Next;

    public Node(object data) {
        Data = data;
        Next = null;
    }
}

class Stack {
    protected Node? top;
    protected int size;

    public Stack() {
        top = null;
        size = 0;
    }

    public bool Empty() {
        return size == 0;
    }

    public int Size() {
        return size;
    }

    public void Push(object data) {
        Node newNode = new Node(data);
        newNode.Next = top;
        top = newNode;
        size++;
    }

    public object? Pop() {
        if (Empty()) return null;
        object data = top!.Data;
        top = top.Next;
        size--;
        return data;
    }

    public object? Peek() {
        return Empty() ? null : top!.Data;
    }
}

class ListEx : Stack {

    public void InsertFront(object data) {
        Push(data);
    }

    public void InsertBack(object data) {
        Node newNode = new Node(data);

        if (Empty()) {
            top = newNode;
        } else {
            Node cur = top!;
            while (cur.Next != null)
                cur = cur.Next;
            cur.Next = newNode;
        }
        size++;
    }

    public object? RemoveBack() {
        if (Empty()) return null;

        if (size == 1) {
            object data = top!.Data;
            top = null;
            size--;
            return data;
        }

        Node cur = top!;
        while (cur.Next!.Next != null)
            cur = cur.Next;

        object d = cur.Next.Data;
        cur.Next = null;
        size--;
        return d;
    }

    public object? Back() {
        if (Empty()) return null;
        Node cur = top!;
        while (cur.Next != null)
            cur = cur.Next;
        return cur.Data;
    }
}

class Program {
    static void Main() {

        Console.WriteLine("=== Stack ===");
        Stack s = new Stack();
        s.Push("Jack");
        s.Push("John");
        s.Push("Joe");

        Console.WriteLine("Peek: " + s.Peek());
        Console.WriteLine("Pop: " + s.Pop());
        Console.WriteLine("Size: " + s.Size());

        Console.WriteLine("\n=== List ===");
        ListEx list = new ListEx();
        list.InsertFront("Jack");
        list.InsertBack("John");
        list.InsertBack("Joe");
        list.InsertBack("Jane");

        Console.WriteLine("Front: " + list.Peek());
        Console.WriteLine("Back: " + list.Back());
        Console.WriteLine("RemoveBack: " + list.RemoveBack());
        Console.WriteLine("Size: " + list.Size());
    }
}
