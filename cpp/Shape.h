#include <iostream>
#include <string>
using namespace std;

class shape{
    protected:
        string name;
    public:
        shape(string name){
            this->name = name;
        }
        
        string getName(){
            return name;
        }
    
        void setName(string name){
            this->name = name;
        }
    
    virtual double area() = 0;

    virtual void shapeInfo(){
        cout << "Shape: " << name << endl;
    }
};

class Circle : public shape{
    protected:
        double radius;
        const double PI = 3.14;
    public:
        Circle(string name, double radius): shape(name){
            this->radius = radius;
        }
    double getRadius(){
        return radius;
    }

    void setRadius(double radius){
        this->radius = radius;
    }

    double area() override {
        return PI * radius * radius;
    }

    void shapeInfo() override {
        cout << "shape: " << name << " radius: " << radius << " area: " << area() << endl;
    }
};

class Rectangle : public shape{
    protected:
        double width;
        double height;
    public:
        Rectangle(string name, double width, double height): shape(name){
            this->width = width;
            this->height = height;
        }

    double getWidth(){
        return width;
    }

    void setWidth(double width){
        this->width = width;
    }

    double getHeight(){
        return height;
    }

    void setHeight(double height){
        this->height = height;
    }

    double area() override {
        return width * height;
    }

    void shapeInfo() override {
        cout << "shape: " << name << " width: " << width << " height: " << height << " area: " << area() << endl;
    }
};

class Cylinder : public Circle{
    protected:
        double length;
    public:
        Cylinder(string name, double radius, double length): Circle(name, radius){
            this->length = length;
        }

    double getLength(){
        return length;
    }

    void setLength(double length){
        this->length = length;
    }

    double volume(){
        return area() * length;
    }

    void shapeInfo() override {
        cout << "shape: " << name << " radius: " << radius << " length: " << length << " volume: " << volume() << endl;
    }
};

class Polygon : public Rectangle{
    protected:
        int n;
    public:
        Polygon(string name, double width, double height, int n): Rectangle(name, width, height){
            this->n = n;
        }

    int getN(){
        return n;
    }

    void setN(int n){
        this->n = n;
    }

    double volume(){
        return area() * n;
    }

    void shapeInfo() override {
        cout << "shape: " << name << " n: " << n << " volume: " << volume() << endl;
    }
};