using System;
using System.Collections.Generic;
using System.Linq;

namespace BusTicketingSystem.Models
{
    public class Ticket
    {
        public int ID { get; set; }
        public int? ConductorId { get; set; }
        public string? PassengerName { get; set; }
        public string? Route { get; set; }
        public string? FromLocation { get; set; }
        public string? ToLocation { get; set; }
        public DateTime DateIssued { get; set; }
        public double Fare { get; set; }
    }

    public class User
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Role { get; set; }
    }

    public class DailyReport
    {
        public DateTime Date { get; set; }
        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}

namespace BusTicketingSystem.Repositories
{
    // Minimal in-memory repositories used by Program.cs
    public class ConductorRepository
    {
        public ConductorRepository() { }
        // minimal stub methods can be added as needed
    }

    public class TicketRepository
    {
        private readonly List<BusTicketingSystem.Models.Ticket> _tickets = new();
        public TicketRepository() { }
        public void Add(BusTicketingSystem.Models.Ticket t) => _tickets.Add(t);
        public IEnumerable<BusTicketingSystem.Models.Ticket> GetAll() => _tickets;
    }

    public class RouteRepository
    {
        public RouteRepository() { }
    }
}

namespace BusTicketingSystem.Hardware
{
    public class PrintingMachine
    {
        public PrintingMachine() { }
        public void Print(BusTicketingSystem.Models.Ticket t) { /* no-op stub */ }
    }
}

namespace BusTicketingSystem.Services
{
    using BusTicketingSystem.Models;
    using BusTicketingSystem.Repositories;

    public interface ITicketingService
    {
        void CreateTicket(Ticket ticket);
        List<Ticket> GetTicketsIssuedByDate(DateTime date);
    }

    public interface IAuthenticationService
    {
        User? Authenticate(string username, string password);
    }

    public interface ILocationService
    {
        IEnumerable<string> GetAllLocations();
    }

    // Minimal concrete implementations to satisfy Program.cs
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ConductorRepository _conductors;
        public AuthenticationService(ConductorRepository conductors)
        {
            _conductors = conductors;
        }
        public User? Authenticate(string username, string password)
        {
            return new User { UserId = 1, Name = username, Role = "Conductor" };
        }
    }

    public class LocationService : ILocationService
    {
        private readonly RouteRepository _routes;
        public LocationService(RouteRepository routes)
        {
            _routes = routes;
        }
        public IEnumerable<string> GetAllLocations()
        {
            return new[] { "LocationA", "LocationB", "LocationC" };
        }
    }

    public class TicketingService : ITicketingService
    {
        private readonly ConductorRepository _conductorRepo;
        private readonly TicketRepository _ticketRepo;
        private readonly RouteRepository _routeRepo;
        private readonly BusTicketingSystem.Hardware.PrintingMachine _printer;

        public TicketingService(ConductorRepository conductorRepo, TicketRepository ticketRepo, RouteRepository routeRepo, BusTicketingSystem.Hardware.PrintingMachine printer)
        {
            _conductorRepo = conductorRepo;
            _ticketRepo = ticketRepo;
            _routeRepo = routeRepo;
            _printer = printer;
        }

        public void CreateTicket(Ticket ticket)
        {
            if (ticket == null) return;
            if (ticket.ID == 0) ticket.ID = new Random().Next(1, int.MaxValue);
            ticket.DateIssued = DateTime.Now;
            _ticketRepo.Add(ticket);
            _printer.Print(ticket);
        }

        public List<Ticket> GetTicketsIssuedByDate(DateTime date)
        {
            var all = _ticketRepo.GetAll();
            return all.Where(t => t.DateIssued.Date == date.Date).ToList();
        }
    }
}
