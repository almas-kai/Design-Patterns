namespace Mediator;

internal sealed class TextBox(IMediator mediator, string name) : Component(mediator, name)
{
    public string Text { get; private set; } = "";

    public void Type(string text)
    {
        if (!Enabled)
        {
            Console.WriteLine($"{Name} is disabled, typing is ignored.");
            return;
        }

        Text = text;
        Console.WriteLine($"{Name} text is \"{Text}\".");
        Changed();
    }
}
