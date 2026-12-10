namespace PropertyProxy;

///<summary>
///  Property proxy: an object that stands in for a plain value. Every read and write goes through it,
///  so validation and change notification live here once, not in every setter.
///  There is deliberately no implicit conversion from <typeparamref name="T" />: with it,
///  "creature.Agility = 12" would replace the whole proxy (and drop its subscribers and validation)
///  instead of changing the value. Keep the proxy in a get-only member and write through <see cref="Value" />.
///</summary>
public sealed class Property<T>
{
    private readonly Func<T, bool>? _isValid;
    private T _value;

    public Property(T initialValue, Func<T, bool>? isValid = null)
    {
        _isValid = isValid;
        EnsureValid(initialValue);
        _value = initialValue;
    }

    ///<summary>
    ///  Raised after the value has changed. The arguments are the old and the new value.
    ///</summary>
    public event Action<T, T>? Changed;

    ///<exception cref="ArgumentException">
    ///  Thrown when the new value is rejected by the validation rule. The value stays unchanged.
    ///</exception>
    public T Value
    {
        get => _value;
        set
        {
            if (EqualityComparer<T>.Default.Equals(_value, value))
            {
                return;
            }

            EnsureValid(value);

            var oldValue = _value;
            _value = value;
            Changed?.Invoke(oldValue, value);
        }
    }

    public static implicit operator T(Property<T> property) => property.Value;

    public override string ToString() => _value?.ToString() ?? string.Empty;

    private void EnsureValid(T value)
    {
        if (_isValid is not null && !_isValid(value))
        {
            throw new ArgumentException($"The value '{value}' is not valid.", nameof(value));
        }
    }
}
