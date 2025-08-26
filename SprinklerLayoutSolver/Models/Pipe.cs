namespace SprinklerLayoutSolver.Models;

internal class Pipe
{
    public Coordinate Start { get; set; }
    public Coordinate End { get; set; }

    public Pipe(Coordinate start, Coordinate end) 
        => (Start, End) = (start, end);
}
