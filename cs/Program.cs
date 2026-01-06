class Program{
    static void Main(string[] args)
    {   
        var c = new Circle("Circle", 5);
        var r = new Rectangle("Rectangle", 5, 10);
        var cy = new Cylinder("Cylinder", 5, 10);
        var p = new Polygon("Polygon", 5, 10, 4);

        c.ShapeInfo();
        r.ShapeInfo();
        cy.ShapeInfo();
        p.ShapeInfo();
        System.Console.WriteLine($"-----------------------------");


        c.Name = "Cal";
        c.Radius = 1.0;
        c.ShapeInfo();

        System.Console.WriteLine($"-----------------------------");

        r.Name = "Rex";
        r.Width = 2.0;
        r.Height = 3.0;
        r.ShapeInfo();

        System.Console.WriteLine($"-----------------------------");

        cy.Name = "Cindy";
        cy.Radius = 2.0;
        cy.Length = 3.0;
        cy.ShapeInfo();

        System.Console.WriteLine($"-----------------------------");

        p.Name = "Pete";
        p.Width = 2.0;
        p.Height = 3.0;
        p.N = 8;
        p.ShapeInfo();

        System.Console.WriteLine("-----------------------------");
    }   
}