using CoworkingHub.Domain.Entities;

namespace CoworkingHub.Infrastructure.Persistence;

public sealed class CoworkingDbContext
{
    private readonly List<Booking> _committedBookings = new();
    private readonly List<Booking> _pendingAdds = new();
    private readonly List<Booking> _pendingUpdates = new();

    public IReadOnlyList<Booking> Bookings => _committedBookings;

    public void StageAdd(Booking booking) => _pendingAdds.Add(booking);

    public void StageUpdate(Booking booking)
    {
        if (!_pendingUpdates.Contains(booking))
            _pendingUpdates.Add(booking);
    }

    public int CommitChanges()
    {
        int affected = _pendingAdds.Count + _pendingUpdates.Count;
        _committedBookings.AddRange(_pendingAdds);
        _pendingAdds.Clear();
        _pendingUpdates.Clear();
        return affected;
    }
}
