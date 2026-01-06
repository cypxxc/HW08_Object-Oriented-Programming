public class Main {

    static class Node {
        Object data;
        Node next;

        Node(Object data) {
            this.data = data;
            this.next = null;
        }
    }

    static class Stack {
        protected Node top;
        protected int size;

        Stack() {
            top = null;
            size = 0;
        }

        boolean empty() {
            return size == 0;
        }

        int size() {
            return size;
        }

        void push(Object data) {
            Node newNode = new Node(data);
            newNode.next = top;
            top = newNode;
            size++;
        }

        Object pop() {
            if (empty()) return null;
            Object data = top.data;
            top = top.next;
            size--;
            return data;
        }

        Object peek() {
            if (empty()) return null;
            return top.data;
        }
    }

    static class ListEx extends Stack {

        void insertFront(Object data) {
            push(data);
        }

        void insertBack(Object data) {
            Node newNode = new Node(data);

            if (empty()) {
                top = newNode;
            } else {
                Node cur = top;
                while (cur.next != null) {
                    cur = cur.next;
                }
                cur.next = newNode;
            }
            size++;
        }

        Object removeBack() {
            if (empty()) return null;

            if (size == 1) {
                Object data = top.data;
                top = null;
                size--;
                return data;
            }

            Node cur = top;
            while (cur.next.next != null) {
                cur = cur.next;
            }

            Object data = cur.next.data;
            cur.next = null;
            size--;
            return data;
        }

        Object back() {
            if (empty()) return null;

            Node cur = top;
            while (cur.next != null) {
                cur = cur.next;
            }
            return cur.data;
        }
    }

    public static void main(String[] args) {

        System.out.println("=== Stack ===");
        Stack s = new Stack();
        s.push("Jack");
        s.push("John");
        s.push("Joe");

        System.out.println("Peek: " + s.peek());
        System.out.println("Pop: " + s.pop());
        System.out.println("Size: " + s.size());

        System.out.println("\n=== List ===");
        ListEx list = new ListEx();
        list.insertFront("Jack");
        list.insertBack("John");
        list.insertBack("Joe");
        list.insertBack("Jane");

        System.out.println("Front: " + list.peek());
        System.out.println("Back: " + list.back());
        System.out.println("RemoveBack: " + list.removeBack());
        System.out.println("Size: " + list.size());
    }
}
