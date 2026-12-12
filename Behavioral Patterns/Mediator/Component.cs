namespace Mediator;

///<summary>
///  A colleague. It knows the mediator, and never the other components.
///</summary>
internal abstract class Component(IMediator mediator, string name)
{
    private bool _enabled = true;

    public string Name => name;

    public bool Enabled
    {
        get => _enabled;
        set
        {
            if (_enabled == value) return;
            _enabled = value;
            Console.WriteLine($"  [{Name} is now {(value ? "enabled" : "disabled")}]");
        }
    }

    protected void Changed() => mediator.Notify(this);
}
