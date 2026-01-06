abstract public class Shape {
    protected String name;

    public Shape(String name) {
        this.name = name;
    }
    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public abstract double area();

    public abstract void ShapeInfo();
}

class Circle extends Shape {
    protected double radius;

    public Circle(String name, double radius) {
        super(name);
        this.radius = radius;
    }

    public double getRadius() {
        return radius;
    }

    public void setRadius(double radius) {
        this.radius = radius;
    }

    @Override
    public double area() {
        return Math.PI * radius * radius;
    }

    @Override
    public void ShapeInfo() {
        System.out.println("shape: " + name + "Radius: " + radius + " Area: " + String.format("%.2f", area()));
    }
}

class Rectangle extends Shape {
    protected double width;
    protected double height;

    public Rectangle(String name, double width, double height) {
        super(name);
        this.width = width;
        this.height = height;
    }

    public double getWidth() {
        return width;
    }

    public void setWidth(double width) {
        this.width = width;
    }

    public double getHeight() {
        return height;
    }

    public void setHeight(double height) {
        this.height = height;
    }

    @Override
    public double area() {
        return width * height;
    }

    @Override
    public void ShapeInfo() {
        System.out.println("shape: " + name + "Width: " + width + " Height: " + height + " Area: " + String.format("%.2f", area()));  
    }
}

class Cylinder extends Circle {
    private double length;

    public Cylinder(String name, double radius, double length) {
        super(name, radius);
        this.length = length;
    }
    public double getLength() {
        return length;
    }

    public void setLength(double length) {
        this.length = length;
    }

    public double volume() {    
        return Math.PI * radius * radius * length;
    }

    @Override
    public void ShapeInfo() {
        System.out.println("shape: " + name + "Length: " + length + " Volume: " + String.format("%.2f", volume()));
    }
}

class Polygon extends Rectangle {
    private int n;

    public Polygon(String name, double width, double height, int n) {
        super(name, width, height);
        this.n = n;
    }

    public int getN() {
        return n;
    }

    public void setN(int n) {
        this.n = n;
    }

    public double volume() {
        return area() * n;
    }

    @Override
    public void ShapeInfo() {
        System.out.println("shape: " + name + "n: " + n + " Volume: " + String.format("%.2f", volume()));
    }
}
