using SprinklerLayoutSolver.Models;

namespace SprinklerLayoutSolver.Helpers;

internal class SprinkleCalculator
{
    /// <summary>
    /// Generating the Sprinkle Coordinates
    /// </summary>
    /// <param name="minX">Minimum X coordinate on the room ceiling</param>
    /// <param name="maxX">Maximum X coordinate on the room ceiling</param>
    /// <param name="minY">Minimum Y coordinate on the room ceiling</param>
    /// <param name="maxY">Maximum Y coordinate on the room ceiling</param>
    /// <param name="margin">Distance between sprinkle and wall</param>
    /// <param name="spacing">Distance between each sprinkle</param>
    /// <param name="z">Z coordinate 2500mm</param>
    /// <returns>Sprinkle Coordinate</returns>
    public static List<Coordinate> GenerateSprinklers(
            double minX, 
            double maxX,
            double minY, 
            double maxY,
            double margin, 
            double spacing, 
            double z)
    {
        var sprinklers = new List<Coordinate>();

        for (double x = minX + margin; x <= maxX - margin; x += spacing)
        {
            for (double y = minY + margin; y <= maxY - margin; y += spacing)
            {
                sprinklers.Add(new Coordinate(x, y, z));
            }
        }

        return sprinklers;
    }

    /// <summary>
    /// Nearest Pipe from each sprinkle
    /// </summary>
    /// <param name="sprinkler">Sprinkle Coordinate</param>
    /// <param name="pipes">Pipes coordinates</param>
    /// <returns>Nearest Pipe and connection coordinate</returns>
    public static (Pipe pipe, Coordinate connectionPoint) FindNearestPipe(
        Coordinate sprinkler, 
        List<Pipe> pipes)
    {
        double minDist = double.MaxValue;
        Pipe nearestPipe = null;
        Coordinate nearestPoint = null;

        foreach (var pipe in pipes)
        {
            var pointOnPipe = MathHelper.ClosestPointOnPipe(sprinkler, pipe);
            double dist = MathHelper.Distance(sprinkler, pointOnPipe);

            if (dist < minDist)
            {
                minDist = dist;
                nearestPipe = pipe;
                nearestPoint = pointOnPipe;
            }
        }

        return (nearestPipe, nearestPoint);
    }

}
