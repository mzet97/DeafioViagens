using DesafioViagens.Domain.Entities;
using DesafioViagens.Domain.Exceptions;
using DesafioViagens.Domain.Repositories;

namespace DesafioViagens.Domain.Services;

public class RouteService(IRouteRepository _routeRepository) : IRouteService
{
    public void CreateRoute(Route newRoute)
    {
        if (newRoute == null)
            throw new ArgumentNullException(nameof(newRoute));

        ValidateRoute(newRoute);

        var existingRoute = _routeRepository.GetRoute(newRoute.Origin.Code, newRoute.Destination.Code);
        if (existingRoute != null)
        {
            throw new ValidationException($"A rota de {newRoute.Origin.Code} para {newRoute.Destination.Code} já existe.");
        }

        _routeRepository.AddRoute(newRoute);
    }

    public void CreateRoute(IEnumerable<Route> routes)
    {
        // Esta operação pode ser ineficiente para grandes listas,
        // mas mantendo a lógica original por enquanto.
        foreach (var route in routes)
        {
            CreateRoute(route);
        }
    }

    public bool DeleteRoute(string origin, string destination)
    {
        // A lógica de deleção agora está totalmente no repositório,
        // que retorna true/false se a deleção ocorreu.
        return _routeRepository.DeleteRoute(origin, destination);
    }

    public IEnumerable<Route> GetAllRoutes()
    {
        return _routeRepository.GetAllRoutes();
    }

    public Route GetRoute(string origin, string destination)
    {
        var route = _routeRepository.GetRoute(origin, destination);
        if (route == null)
        {
            throw new NotFoundException($"Rota não encontrada: {origin} -> {destination}");
        }
        return route;
    }

    public bool UpdateRoute(string origin, string destination, Route updated)
    {
        ValidateRoute(updated);

        var existingRoute = _routeRepository.GetRoute(origin, destination);
        if (existingRoute == null)
        {
            throw new NotFoundException($"A rota de {origin} para {destination} não foi encontrada para atualização.");
        }

        // Verifica se houve alguma alteração real
        if (existingRoute.Origin.Code.Equals(updated.Origin.Code, StringComparison.OrdinalIgnoreCase) &&
            existingRoute.Destination.Code.Equals(updated.Destination.Code, StringComparison.OrdinalIgnoreCase) &&
            existingRoute.Cost == updated.Cost)
        {
            return false; // Nenhuma alteração
        }

        // A atualização agora é feita no repositório, que lida com a substituição.
        _routeRepository.UpdateRoute(origin, destination, updated);

        return true;
    }

    private void ValidateRoute(Route route)
    {
        if (route.Cost <= 0)
        {
            throw new ValidationException("O custo da rota deve ser maior que zero.");
        }

        if (route.Origin == null || string.IsNullOrWhiteSpace(route.Origin.Code))
        {
            throw new ValidationException("O aeroporto de origem é obrigatório.");
        }

        if (route.Destination == null || string.IsNullOrWhiteSpace(route.Destination.Code))
        {
            throw new ValidationException("O aeroporto de destino é obrigatório.");
        }
    }
}
