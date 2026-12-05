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
- A deep copy also copies the objects that the fields refer to. You can write it by hand, or use serialization: serialize the object, then deserialize the result into a new object (see [Deep copy with serialization](#deep-copy-with-serialization)).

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

## Deep copy with serialization

Serializing an object and deserializing the result gives you a deep copy, because the whole object graph is written out and then rebuilt. It's convenient when the graph is big, but it is slower than a manual copy and allocates more. The serializer you choose decides what exactly gets copied:

**JSON** (`System.Text.Json`)

- The most common choice. It's readable and has no extra dependencies.
- It copies public properties by default. Fields need `IncludeFields`, and private members are skipped unless you mark them (e.g. with `[JsonInclude]`).
- It needs a public parameterless constructor, or a constructor marked with `[JsonConstructor]`. Constructor logic runs during deserialization.
- Circular references throw by default. Set `ReferenceHandler` to `Preserve` (keeps the references) or `IgnoreCycles` (drops them).
- If you serialize through a base type, the clone loses the derived type unless you configure polymorphism (e.g. `[JsonDerivedType]`).

**XML** (`XmlSerializer` or `DataContractSerializer`)

- `XmlSerializer` copies public read/write properties and fields, and needs a public parameterless constructor. It doesn't support circular references or interface-typed members.
- `DataContractSerializer` is opt-in (`[DataContract]` and `[DataMember]`), can copy private members, doesn't call constructors, and can preserve object references (`preserveObjectReferences: true`).
- XML is more verbose and slower than JSON, so it's rarely the best choice for cloning unless you already use it.

**Binary**

- `BinaryFormatter` must not be used. It is insecure, and it has been removed from modern .NET (it always throws since .NET 9), so it's not an option on this project.
- If you need a compact and fast binary format, use a third-party library such as MessagePack, protobuf-net or MemoryPack. They are fast, but they usually require attributes or a schema on your types.

A generic JSON helper looks like this:

```csharp
public static T DeepClone<T>(T source)
{
    string json = JsonSerializer.Serialize(source);
    return JsonSerializer.Deserialize<T>(json)!;
}
```

Whichever you choose, check that the clone actually equals the original in the parts you care about. Serializers silently skip what they can't handle (private state, ignored members, unsupported types), so the result can be a partial copy.

## Pros

1. You can avoid repeating expensive initialization by copying an already prepared object.
2. Client code doesn't depend on the concrete classes of the objects that it clones.
3. It's an alternative to subclassing for configuring objects differently: clone a preconfigured object and change what you need.

## Cons

1. Deep copying objects with circular references or complex graphs is tricky.
2. Every class that supports cloning has to implement it, and has to keep it up to date when fields are added.

## JavaScript

* JavaScript is natively prototype-based: `Object.create(proto)` makes an object that inherits from another one, and the prototype chain is the language's core mechanism.
* Spread (`{ ...obj }`) and `Object.assign` copy only one level (shallow).
* `structuredClone` makes a deep copy, including `Date`, `Map`, `Set` and circular references. It throws on functions, and it drops the prototype, so class instances come back as plain objects without their methods.
* A `JSON.parse(JSON.stringify(obj))` round trip is a deep copy only for plain data: dates become strings, `Map` and `Set` become `{}`, and `undefined` and functions are lost.

## TypeScript

* A small `interface Cloneable<T> { clone(): T }` is the usual contract.
* `structuredClone<T>` is typed as returning `T`, but a class instance comes back as a plain object without methods, so the type can be wrong. Rebuild the instance, or write an explicit `clone()`.
