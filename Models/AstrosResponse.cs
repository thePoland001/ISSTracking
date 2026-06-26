namespace ISSTracking.Models;
public record Astronaut(string Name, string Craft);

public record AstrosResponse(
    string Message,
    int Number,
    List<Astronaut> People
);