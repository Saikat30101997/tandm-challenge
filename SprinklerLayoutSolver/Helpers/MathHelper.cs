using SprinklerLayoutSolver.Models;

namespace SprinklerLayoutSolver.Helpers;

internal class MathHelper
{
    /// <summary>
    /// Method is using to find the closest point on pipe from sprinkles
    /// </summary>
    /// <param name="point">Coordinate from sprinkle</param>
    /// <param name="pipe">Start and End Coordinate for each pipe</param>
    /// <returns></returns>
    public static Coordinate ClosestPointOnPipe(Coordinate point, Pipe pipe)
    {
        var a = pipe.Start;
        var b = pipe.End;

        double abX = b.X - a.X;
        double abY = b.Y - a.Y;
        double abZ = b.Z - a.Z;

        double apX = point.X - a.X;
        double apY = point.Y - a.Y;
        double apZ = point.Z - a.Z;

        double ab_ap = abX * apX + abY * apY + abZ * apZ;
        double ab_ab = abX * abX + abY * abY + abZ * abZ;

        double t = ab_ab == 0 ? 0 : ab_ap / ab_ab;
        t = Math.Max(0, Math.Min(1, t));

        return new Coordinate(a.X + abX * t, a.Y + abY * t, a.Z + abZ * t);
    }

    /// <summary>
    /// Find the distance from sprinkle to pipe
    /// </summary>
    /// <param name="a1">Sprinle coordinate</param>
    /// <param name="a2">Closest point Coordinate</param>
    /// <returns></returns>
    public static double Distance(Coordinate a1, Coordinate a2)
    {
        double dx = a1.X - a2.X;
        double dy = a1.Y - a2.Y;
        double dz = a1.Z - a2.Z;
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }
}
