
using Eventify_projetDotnet.Data;
using Eventify_projetDotnet.Models;
using Eventify_projetDotnet.Services.ServiceContracts;
using Microsoft.EntityFrameworkCore;

namespace Eventify_projetDotnet.Services.Services
{
    public class EventService : IEventService
    {
        private readonly ApplicationDbContext _context;

        public EventService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Event>> GetAllAsync(
            string? searchString,
            string? sortOrder,
            int pageNumber,
            int pageSize)
        {
            IQueryable<Event> query = _context.Events;

            // Recherche par titre
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(e => e.Title.Contains(searchString));
            }

            // Tri par date
            switch (sortOrder)
            {
                case "date_desc":
                    query = query.OrderByDescending(e => e.StartDate)
                                 .ThenBy(e => e.Id);
                    break;

                default:
                    query = query.OrderBy(e => e.StartDate)
                                 .ThenBy(e => e.Id);
                    break;
            }

            // Pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(string? searchString)
        {
            IQueryable<Event> query = _context.Events;

            // Compter les événements correspondant à la recherche
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(e => e.Title.Contains(searchString));
            }

            return await query.CountAsync();
        }

        public async Task<Event?> GetByIdAsync(int id)
        {
            return await _context.Events.FindAsync(id);
        }

        public async Task CreateAsync(Event newEvent)
        {
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
        }

       public async Task UpdateAsync(Event updatedEvent)
{
    var existingEvent = await _context.Events.FindAsync(updatedEvent.Id);

    if (existingEvent == null)
    {
        return;
    }

    existingEvent.Title = updatedEvent.Title;
    existingEvent.Description = updatedEvent.Description;
    existingEvent.Location = updatedEvent.Location;
    existingEvent.StartDate = updatedEvent.StartDate;
    existingEvent.EndDate = updatedEvent.EndDate;
    existingEvent.Capacity = updatedEvent.Capacity;
    existingEvent.CategoryId = updatedEvent.CategoryId;
    existingEvent.ImageUrl = updatedEvent.ImageUrl;

    await _context.SaveChangesAsync();
}

        public async Task DeleteAsync(int id)
        {
            var eventToDelete = await _context.Events.FindAsync(id);

            if (eventToDelete != null)
            {
                _context.Events.Remove(eventToDelete);
                await _context.SaveChangesAsync();
            }
        }
    }
}
