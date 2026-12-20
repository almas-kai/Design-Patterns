using State;

var radio = new Radio();

Console.WriteLine("1. The radio is off:");
radio.TurnOff();
radio.Play();

Console.WriteLine("\n2. Turn it on:");
radio.TurnOn();
radio.TurnOn();

Console.WriteLine("\n3. Play music:");
radio.Play();
radio.Play();

Console.WriteLine("\n4. Turn it off:");
radio.TurnOff();
radio.Play();
