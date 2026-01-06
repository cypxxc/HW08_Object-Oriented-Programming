public class Main {
    public static void main(String[] args) {
        Circle c = new Circle("Circle", 5.0);
        c.ShapeInfo();

        Rectangle r = new Rectangle("Rectangle", 5.0, 10.0);
        r.ShapeInfo();

        Cylinder cy = new Cylinder("Cylinder", 5.0, 10.0);
        cy.ShapeInfo();

        Polygon py = new Polygon("Polygon", 5.0, 10.0, 6);
        py.ShapeInfo();
    }
}
