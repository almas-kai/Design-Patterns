# Prototype Pattern

The Prototype pattern allows you to create an instance of a class by cloning another instance of the same class.

## Usage Cases

1. When you want to avoid resource-intensive operations during the initialization of a new object. Instead, you copy the results without performing heavy computational operations.
2. When you want to avoid creating too many subclasses to configure objects differently. Instead, you copy and make modifications as needed.
3. When you need to create objects dynamically without knowing their exact classes at compile time. You use a general interface and clone objects without specifying their classes.

## Implementation Details

There are two main ways to implement this pattern:

1. A copy constructor: a constructor that accepts an object of the same class and copies its state.
2. A cloning method: a method (e.g. `Clone()`) that returns a copy of the object.

Note that cloning doesn't call your constructor logic when you use `MemberwiseClone`, so anything that the constructor sets up is copied as it is, not recreated.

Think carefully whether to use shallow or deep copying:

- A shallow copy copies the fields, so reference-type fields in the original and in the clone point to the same objects.
- A deep copy also copies the objects that the fields refer to. You can write it by hand, or use serialization (e.g. to JSON and back). Serialization is slower, it usually skips private state, and it has trouble with circular references.

C# has `ICloneable`, but it doesn't specify whether the cloning must be deep or not, and it returns `object`, so callers need a cast. For that reason define your own interface, ideally a generic one that returns the concrete type:

```csharp
public interface IPrototype<T>
{
    public T Clone();
}
```

`MemberwiseClone` might be enough sometimes:

>The [MemberwiseClone](https://learn.microsoft.com/en-us/dotnet/api/system.object.memberwiseclone?view=net-9.0) method creates a shallow copy by creating a new object, and then copying the nonstatic fields of the current object to the new object. If a field is a value type, a bit-by-bit copy of the field is performed. If a field is a reference type, the reference is copied but the referred object is not; therefore, the original object and its clone refer to the same object.

```csharp
public SuperComputer Clone()
{
    return (SuperComputer)MemberwiseClone();
}
```

Sometimes a prototype registry is added: a store of ready-made, preconfigured prototypes that clients clone by a key, instead of building objects from scratch.

## Pros

1. You can avoid repeating expensive initialization by copying an already prepared object.
2. Client code doesn't depend on the concrete classes of the objects that it clones.
3. It's an alternative to subclassing for configuring objects differently: clone a preconfigured object and change what you need.

## Cons

1. Deep copying objects with circular references or complex graphs is tricky.
2. Every class that supports cloning has to implement it, and has to keep it up to date when fields are added.
