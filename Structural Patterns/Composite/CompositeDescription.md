# Composite Structural Pattern

Composite arranges objects into a tree and lets clients treat single objects and whole groups of objects in the same way. The client calls one interface and doesn't care whether it is talking to a simple element or to a container that holds many other elements.

Example: a file system. A `Folder` can contain files and other folders. Asking any item for its `Size` or telling it to `Delete` works the same, and a folder passes the call down to everything inside it (`Program` shows a tree three levels deep).

## When to use it

* Your model is naturally a tree (file system, UI controls, organization chart, menu, expression tree).
* You want clients to handle simple and complex elements uniformly.
* The operations over the whole tree matter more than the individual elements.

## Roles

* **Component** (`IFileSystemItem`): the common interface for every element in the tree.
* **Leaf** (`FileNode`): a simple element without children. It does the real work.
* **Composite** (`Folder`): a container that stores components (leaves or other composites) and delegates the work to them, usually combining the results (here `Size` is the sum of the children plus an overhead).
* **Client** (`Program`): works with everything through the component interface.

## Implementation steps

1. Make sure the model can be represented as a tree of simple elements and containers.
2. Declare the component interface with the operations that make sense for both.
3. Create the leaf class(es).
4. Create the composite class. It keeps a collection of components (typed as the interface, so it accepts both leaves and composites), implements the operations by delegating to the children, and provides methods to add and remove children.

## Transparency vs safety

Where do `Add` and `Remove` live?

* **Transparent:** in the component interface. Clients treat everything uniformly, but a leaf has to implement methods that make no sense for it (usually by throwing).
* **Safe:** only in the composite (this example). A leaf can't be misused, but a client that wants to add children must know it holds a `Folder`.

## Pros

* Working with tree structures is simple, thanks to polymorphism and recursion.
* OCP: you can add new element types without changing the existing code.

## Cons

* The component interface can become too general, and it's hard to restrict which types of components a composite may contain (the type system doesn't help here).
* Operations that make sense for only some elements are awkward to express in the shared interface.

## Compared with other patterns

* **Decorator** has a similar recursive structure, but it wraps exactly one object to add behaviour, while Composite groups many children and aggregates their results.
* **Iterator** and **Visitor** are often used to traverse a Composite tree or to run operations over it without adding them to the element classes.
* **Flyweight** can be used to save memory when the tree has many identical leaves.
 

## JavaScript

* Leaves and containers only need to share the same method names. No common interface is required, and recursion does the work.
* The DOM is the best-known example: an element and its `children` form a tree, and you can treat a single node or a whole subtree the same way.

## TypeScript

* Besides the class form, a tree can be a discriminated union (`type Node = File | Folder`, with a `kind` field). A `switch` on `kind` is then checked for exhaustiveness.
* In the interface form, `children` can exist only on the container type, which gives the "safe" variant for free.
