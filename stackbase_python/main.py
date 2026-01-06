class Node:
    def __init__(self, data):
        self.data = data
        self.next = None


class Stack:
    def __init__(self):
        self.top = None
        self.size = 0

    def empty(self):
        return self.size == 0

    def push(self, data):
        node = Node(data)
        node.next = self.top
        self.top = node
        self.size += 1

    def pop(self):
        if self.empty():
            return None
        data = self.top.data
        self.top = self.top.next
        self.size -= 1
        return data

    def peek(self):
        return None if self.empty() else self.top.data


class List(Stack):

    def insertFront(self, data):
        self.push(data)

    def insertBack(self, data):
        node = Node(data)
        if self.empty():
            self.top = node
        else:
            cur = self.top
            while cur.next:
                cur = cur.next
            cur.next = node
        self.size += 1

    def removeBack(self):
        if self.empty():
            return None
        if self.size == 1:
            data = self.top.data
            self.top = None
            self.size -= 1
            return data
        cur = self.top
        while cur.next.next:
            cur = cur.next
        data = cur.next.data
        cur.next = None
        self.size -= 1
        return data

    def remove(self, index):
        if index < 0 or index >= self.size:
            return None
        if index == 0:
            return self.pop()
        cur = self.top
        for _ in range(index - 1):
            cur = cur.next
        data = cur.next.data
        cur.next = cur.next.next
        self.size -= 1
        return data

    def peekFront(self):
        return self.peek()

    def back(self):
        if self.empty():
            return None
        cur = self.top
        while cur.next:
            cur = cur.next
        return cur.data


# test
lst = List()
lst.insertFront("Jack")
lst.insertBack("John")
lst.insertBack("Joe")
lst.insertBack("Jane")

print(lst.peekFront())
print(lst.back())
print(lst.remove(1))
print(lst.removeBack())
