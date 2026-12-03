namespace Core.Characters;

/// <summary>
/// Chain of Responsibility: a handler changes the damage and passes the result to the next handler.
/// A new combat rule (resistance, critical hit, shield) is a new handler, the existing ones stay untouched.
/// </summary>
internal abstract class DamageHandler
{
    private DamageHandler? _next;

    /// <summary>Links the next handler and returns it, so a chain can be built in one expression.</summary>
    public DamageHandler SetNext(DamageHandler next)
    {
        _next = next;
        return next;
    }

    /// <summary>Handles the damage and gives the result to the rest of the chain.</summary>
    public int Handle(int damage, DamageContext context)
    {
        int result = Process(damage, context);
        return _next is null ? result : _next.Handle(result, context);
    }

    /// <summary>The own step of the handler.</summary>
    protected abstract int Process(int damage, DamageContext context);
}