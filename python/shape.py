import math

class Shape:
    def __init__(self, name):
        self._name = name

    @property
    def name(self):
        return self._name
    @name.setter
    def name(self, name):
        self._name = name
    
    def area(self):
        pass
    
    def shapeInfo(self):
        pass

class Circle(Shape):
    def __init__(self, name, radius):
        super().__init__(name)
        self._radius = radius
    
    @property
    def radius(self):
        return self._radius
    
    @radius.setter
    def radius(self, radius):
        self._radius = radius
    
    def area(self):
        return math.pi * self.radius ** 2
    
    def shapeInfo(self):
        print(f"Shape : {self.name} Radius : {self.radius} Area : {self.area():.2f}")
    
class Cylinder(Circle):
    def __init__(self, name, radius, length):
        super().__init__(name, radius)
        self._length = length
    
    @property
    def length(self):
        return self._length
    
    @length.setter
    def length(self, length):
        self._length = length
    
    def area(self):
        return 2 * math.pi * self.radius * (self.radius + self.length)
    
    def volume(self):
        return super().area() * self.length
    
    def shapeInfo(self):
        print(f"Shape : {self.name} Radius : {self.radius} Length : {self.length} Volume : {self.volume():.2f} Surface : {self.area():.2f}")

class Rectangle(Shape):
    def __init__(self, name, width, height):
        super().__init__(name)
        self._width = width
        self._height = height

    @property
    def width(self):
        return self._width

    @width.setter
    def width(self, width):
        self._width = width
    
    @property
    def height(self):
        return self._height
    
    @height.setter
    def height(self, height):
        self._height = height

    def area(self):
        return self.width * self.height

    def shapeInfo(self):
        print(f"Shape : {self.name} Width : {self.width} Height : {self.height} Area : {self.area():.2f}")

class Polygon(Rectangle):
    def __init__(self, name, width, height, n):
        super().__init__(name, width, height)
        self._n = n
    
    @property
    def n(self):
        return self._n
    @n.setter
    def n(self, n):
        self._n = n
    
    def volume(self):
        return self.area() * self.n /2
    
    def shapeInfo(self):
        print(f"Shape : {self.name} Width : {self.width} Height : {self.height} N : {self.n} Volume : {self.volume():.2f}")