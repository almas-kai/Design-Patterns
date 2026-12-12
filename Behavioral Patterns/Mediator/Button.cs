namespace Mediator;

internal sealed class Button(IMediator mediator, string name) : Component(mediator, name)
{
    public void Click()
    {
        if (!Enabled)
        {
            Console.WriteLine($"{Name} is disabled, the click is ignored.");
            return;
        }

        Console.WriteLine($"{Name} is clicked.");
        Changed();
    }
}
