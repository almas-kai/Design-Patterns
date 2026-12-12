namespace Mediator;

internal sealed class CheckBox(IMediator mediator, string name) : Component(mediator, name)
{
    public bool Checked { get; private set; }

    public void Toggle()
    {
        Checked = !Checked;
        Console.WriteLine($"{Name} is {(Checked ? "checked" : "unchecked")}.");
        Changed();
    }
}
