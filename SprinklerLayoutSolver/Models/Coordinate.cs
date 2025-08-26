namespace SprinklerLayoutSolver.Models;

internal class Coordinate
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }

    public Coordinate(double x, double y, double z) => (X, Y, Z) = (x, y, z);

    public override string ToString() => $"({X:F2}, {Y:F2}, {Z:F2})";
}
