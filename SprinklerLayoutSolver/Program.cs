
using SprinklerLayoutSolver.Helpers;
using SprinklerLayoutSolver.Models;

// Room Coordinates
var ceilingPoints = new List<Coordinate>
        {
            new (97500.00, 34000.00, 2500.00),
            new (85647.67, 43193.61, 2500.00),
            new (91776.75, 51095.16, 2500.00),
            new (103629.07, 41901.55, 2500.00)
        };

// Room Max and Min Coordinates
double minX = ceilingPoints.Min(p => p.X);
double maxX = ceilingPoints.Max(p => p.X);
double minY = ceilingPoints.Min(p => p.Y);
double maxY = ceilingPoints.Max(p => p.Y);

// Ceiling Height 2500mm
double z = ceilingPoints[0].Z; 

// Pipes Coordinates
var pipes = new List<Pipe>
        {
            new (new Coordinate(98242.11, 36588.29, 3000.00), new Coordinate(87970.10, 44556.09, 3500.00)),
            new (new Coordinate(99774.38, 38563.68, 3500.00), new Coordinate(89502.37, 46531.47, 3000.00)),
            new (new Coordinate(101306.65, 40539.07, 3000.00), new Coordinate(91034.63, 48506.86, 3000.00))
        };

double margin = 2500;
double spacing = 2500;

// Number of Sprinkles
var sprinklers = SprinkleCalculator.GenerateSprinklers(minX, maxX, minY, maxY, margin, spacing, z);

Console.WriteLine($"Total sprinklers: {sprinklers.Count}\n");


int count = 1;
foreach (var s in sprinklers)
{
    var (pipe, connectionPoint) = SprinkleCalculator.FindNearestPipe(s, pipes);
    int pipeNumber = pipes.IndexOf(pipe) + 1;
    double distance = MathHelper.Distance(s, connectionPoint);

    Console.WriteLine(
        $"Sprinkler {count}: {s} -> Connected to Pipe {pipeNumber} at {connectionPoint}, Distance = {distance:F2} mm"
    );
    count++;
}

