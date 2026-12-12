namespace Mediator;

///<summary>
///  The concrete mediator. It creates the components and holds all the rules about how they affect each other.
///</summary>
internal sealed class SignUpDialog : IMediator
{
    public CheckBox Subscribe { get; }
    public TextBox Email { get; }
    public Button Submit { get; }

    public SignUpDialog()
    {
        Subscribe = new CheckBox(this, "Subscribe");
        Email = new TextBox(this, "Email");
        Submit = new Button(this, "Submit");
        ApplyRules();
    }

    public void Notify(Component sender)
    {
        if (sender == Submit)
        {
            Console.WriteLine(Subscribe.Checked
                ? $"Signed up, news will be sent to {Email.Text}."
                : "Signed up without the newsletter.");
            return;
        }

        ApplyRules();
    }

    // Every rule is here, so a new component means a change in this class only.
    private void ApplyRules()
    {
        Email.Enabled = Subscribe.Checked;
        Submit.Enabled = !Subscribe.Checked || Email.Text.Length > 0;
    }
}
