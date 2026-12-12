using Mediator;

var dialog = new SignUpDialog();

Console.WriteLine("\n1. The email box is disabled until the checkbox is checked.");
dialog.Email.Type("ann@example.com");

Console.WriteLine("\n2. Checking the box enables the email box and disables Submit.");
dialog.Subscribe.Toggle();
dialog.Submit.Click();

Console.WriteLine("\n3. Typing an email enables Submit.");
dialog.Email.Type("ann@example.com");
dialog.Submit.Click();

Console.WriteLine("\n4. Unchecking the box lets Submit work without an email.");
dialog.Subscribe.Toggle();
dialog.Submit.Click();
