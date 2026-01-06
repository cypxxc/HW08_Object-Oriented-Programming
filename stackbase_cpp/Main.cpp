#include <iostream>
using namespace std;

class Node {
public:
    string data;
    Node* next;

    Node(string d) {
        data = d;
        next = NULL;
    }
};

class Stack {
protected:
    Node* top;
    int size;

public:
    Stack() {
        top = NULL;
        size = 0;
    }

    bool empty() {
        return size == 0;
    }

    void push(string data) {
        Node* n = new Node(data);
        n->next = top;
        top = n;
        size++;
    }

    string pop() {
        if (empty()) return "";
        string d = top->data;
        Node* tmp = top;
        top = top->next;
        delete tmp;
        size--;
        return d;
    }

    string peek() {
        return empty() ? "" : top->data;
    }
};

class List : public Stack {
public:
    void insertFront(string data) {
        push(data);
    }

    void insertBack(string data) {
        Node* n = new Node(data);
        if (empty()) {
            top = n;
        } else {
            Node* cur = top;
            while (cur->next)
                cur = cur->next;
            cur->next = n;
        }
        size++;
    }

    string removeBack() {
        if (empty()) return "";
        if (size == 1) {
            string d = top->data;
            delete top;
            top = NULL;
            size--;
            return d;
        }
        Node* cur = top;
        while (cur->next->next)
            cur = cur->next;

        string d = cur->next->data;
        delete cur->next;
        cur->next = NULL;
        size--;
        return d;
    }
};

int main() {
    List list;
    list.insertFront("Jack");
    list.insertBack("John");
    list.insertBack("Joe");
    list.insertBack("Jane");

    cout << list.peek() << endl;
    cout << list.removeBack() << endl;
}
