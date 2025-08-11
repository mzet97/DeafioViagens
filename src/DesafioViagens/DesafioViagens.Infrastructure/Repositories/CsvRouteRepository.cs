using DesafioViagens.Domain.Entities;
using DesafioViagens.Domain.Repositories;

namespace DesafioViagens.Infrastructure.Repositories;

public class CsvRouteRepository : IRouteRepository
{
    private static readonly object _fileLock = new();
    private readonly string _csvPath;
    private readonly List<Route> _routes;

    public CsvRouteRepository(string csvPath)
    {
        _csvPath = csvPath;
        _routes = LoadRoutesFromCsv();
    }

    private List<Route> LoadRoutesFromCsv()
    {
        var routes = new List<Route>();

        if (!File.Exists(_csvPath))
            return routes;

        foreach (var line in File.ReadAllLines(_csvPath))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var parts = line.Split(',');
            if (parts.Length != 3)
                continue; // Idealmente, logaríamos esse erro

            var origin = new Airport(parts[0].Trim());
            var destination = new Airport(parts[1].Trim());

            if (!int.TryParse(parts[2].Trim(), out int cost))
                continue; // Idealmente, logaríamos esse erro

            routes.Add(new Route(origin, destination, cost));
        }

        return routes;
    }

    public IEnumerable<Route> GetAllRoutes()
    {
        return _routes;
    }

    public void AddRoute(Route route)
    {
        lock (_fileLock)
        {
            _routes.Add(route);

            var line = $"{route.Origin.Code},{route.Destination.Code},{route.Cost}";
            File.AppendAllText(_csvPath, line + Environment.NewLine);
        }
    }

    public void UpdateRoute(string originCode, string destinationCode, Route updatedRoute)
    {
        var existing = _routes.FirstOrDefault(r =>
            r.Origin.Code.Equals(originCode, StringComparison.OrdinalIgnoreCase) &&
            r.Destination.Code.Equals(destinationCode, StringComparison.OrdinalIgnoreCase));

        if (existing == null)
        {
            // Mantendo a exceção para consistência com o código original
            throw new KeyNotFoundException($"Não foi encontrada rota {originCode} -> {destinationCode} para atualizar.");
        }

        _routes.Remove(existing);
        _routes.Add(updatedRoute);

        RewriteCsv(_routes);
    }

    public bool DeleteRoute(string originCode, string destinationCode)
    {
        var toDelete = _routes.FirstOrDefault(r =>
            r.Origin.Code.Equals(originCode, StringComparison.OrdinalIgnoreCase) &&
            r.Destination.Code.Equals(destinationCode, StringComparison.OrdinalIgnoreCase));

        if (toDelete == null)
        {
            return false;
        }

        _routes.Remove(toDelete);
        RewriteCsv(_routes);
        return true;
    }

    private void RewriteCsv(IEnumerable<Route> routes)
    {
        lock (_fileLock)
        {
            var lines = routes.Select(r => $"{r.Origin.Code},{r.Destination.Code},{r.Cost}");
            File.WriteAllLines(_csvPath, lines);
        }
    }

    public Route? GetRoute(string origin, string destination)
    {
       return _routes.FirstOrDefault(r =>
            r.Origin.Code.Equals(origin, StringComparison.OrdinalIgnoreCase) &&
            r.Destination.Code.Equals(destination, StringComparison.OrdinalIgnoreCase));
    }
}