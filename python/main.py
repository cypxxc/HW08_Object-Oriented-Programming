from shape import Circle, Rectangle, Cylinder, Polygon

c = Circle("Circle", 5)
r = Rectangle("Rectangle", 5, 10)
cy = Cylinder("Cylinder", 5, 10)
p = Polygon("Polygon", 5, 10, 3)

c.shapeInfo()
r.shapeInfo()
cy.shapeInfo()
p.shapeInfo()

print(f"")

c.name = "New Circle"
c.radius = 10
c.shapeInfo()
