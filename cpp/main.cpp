#include "Shape.h"
using namespace std;


int main(){
    Circle c ("Circle", 5);
    c.shapeInfo();

    Rectangle r ("Rectangle", 5, 10);
    r.shapeInfo();

    Cylinder cy ("Cylinder", 5, 5);
    cy.shapeInfo();

    Polygon p ("Polygon", 5, 5, 5);
    p.shapeInfo();

    c.setName("abc");
    c.setRadius(10);  
    c.shapeInfo();
}