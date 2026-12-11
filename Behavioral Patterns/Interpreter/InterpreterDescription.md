# Interpreter

Interpreter defines a small language as a set of classes, one class for each rule of the grammar. A sentence in that language becomes a tree of objects (a syntax tree), and each node knows how to compute its own meaning, usually by asking its children.

Example: a tiny arithmetic language with numbers, variables, `+`, `-`, `*`, and brackets. `NumberExpression` and `VariableExpression` are the leaves. `AddExpression`, `SubtractExpression`, and `MultiplyExpression` are made of two other expressions. `Context` holds the values of the variables. See `Program.cs`: it builds `(2 + 3) * x` by hand and interprets the same tree with two different contexts, then builds trees from text with `Parser` and shows the errors for bad input.

## The problem it solves

A program sometimes has to evaluate rules that are given as text or data: a formula, a filter, a search query, a config rule. One big method full of `if` and string splitting grows fast and breaks when a new operator is added. With the pattern, each rule of the language is a class, the sentence is a tree of those classes, and a new operator is a new class.

## When to use it

Use it when you notice these signs:

* **A simple, stable language needs to be evaluated.** The grammar is small, with a handful of rules.
* **The same sentence must be evaluated many times,** with different data. The tree is built once, and `Interpret` is called with a new context.
* **The rules form a tree.** Operators contain other operators, and the meaning of the whole comes from the meaning of the parts.

Skip it when:

* The grammar is big or changes all the time. Hundreds of classes are hard to keep, and a parser generator (ANTLR, Pidgin, Sprache) is better.
* Speed matters. Walking a tree of objects is slower than running compiled code.
* A delegate or a lambda is enough. If the rule is written in code, you don't need a language.
* Only one operation is needed on the tree, and the tree is never extended. A `switch` over a few node types can be simpler.

A rule of thumb: the pattern fits a language you can describe in a few lines of grammar.

## Roles

* **Abstract expression** (`IExpression`): declares `Interpret`.
* **Terminal expression** (`NumberExpression`, `VariableExpression`): a leaf. It has no child expressions.
* **Non-terminal expression** (`AddExpression`, `SubtractExpression`, `MultiplyExpression`): holds other expressions and combines their results.
* **Context** (`Context`): the information outside the tree that the nodes need, here the variables.
* **Client** (`Program.cs`, with `Parser`): builds the tree, or has it built from text, and calls `Interpret`. The pattern does not say how the tree is made.

## Implementation steps

1. Write the grammar of the language, in a few lines. One rule means one class.
2. Define the expression interface with `Interpret`, taking the context.
3. Write a terminal expression for each basic item (a number, a variable).
4. Write a non-terminal expression for each rule that combines others. It keeps its child expressions and calls `Interpret` on them.
5. Write the context for the data the expressions share.
6. Build the tree, by hand or with a parser, and call `Interpret` on the root.

## Pitfalls

* **The pattern does not parse text.** It only describes how a ready tree is evaluated. Turning text into the tree is a separate job, which `Parser` does here. Mixing the two makes both worse.
* **Precedence and brackets.** `1 + 2 * 3` must give 7, not 9. In a tree this comes from the shape: the parser reads a product inside a sum, so `*` ends up deeper and is calculated first.
* **Left to right.** `10 - 4 - 3` must be `(10 - 4) - 3`. A loop in the parser, not a recursion to the right, gives the right shape.
* **Errors in the sentence.** Bad input needs a clear error with a position, not a crash deep in the tree. `Parser` throws a `FormatException` with the position.
* **Errors in the context.** A variable that is not defined is found only when the tree runs, not when it is built. Here `Context.Get` throws a clear error.
* **Mutable state in nodes.** A tree that is reused, or shared between threads, should keep no state in its nodes. State goes in the context.
* **The grammar grows.** Each new feature is a new class and a new parser rule. If you keep adding, change to a real parser.

## Pros

* Adding a new rule or operator is a new class, and the existing ones don't change (OCP).
* Each rule is one small class (SRP).
* The tree is built once and used many times, with different contexts.
* The grammar is visible in the code: the classes match the rules.
* The same tree can also be printed, checked, or optimized, as it is data.

## Cons

* A large grammar means very many classes, and they are hard to maintain.
* Slower than compiled code, since evaluation walks the tree and calls virtual methods.
* The pattern gives no parser, so the text-to-tree part has to be written or taken from a library.
* Adding a new operation on all nodes (print, validate) means changing every class, unless you use the Visitor pattern.

## In .NET

* **Expression trees** (`System.Linq.Expressions`) are this pattern built into the framework: `Expression.Add`, `Expression.Constant`, `Expression.Parameter` make a tree, and `Compile()` turns it into a delegate. EF Core reads such trees to make SQL from a lambda.
* **`Regex`** reads a pattern as a small language, and the engine interprets it.
* **Roslyn** (the C# compiler) builds a syntax tree for C# code, and Roslyn scripting can interpret it.
* **`DataTable.Compute`** and `DataColumn.Expression` evaluate expression strings.
* **Parser libraries** (Sprache, Pidgin, ANTLR) build the tree from text, and the pattern evaluates it.
* A small language is often a `record` hierarchy with a `switch` expression. It is shorter than classes with `Interpret`, and it is a good choice when the node types don't grow.

## Compared with other patterns

* **Composite**: the syntax tree is a composite. Terminal expressions are the leaves, non-terminal ones are the containers.
* **Visitor**: puts the operations outside the nodes, so evaluating, printing, and checking can be added without changing the classes. It is the usual partner of Interpreter for bigger languages.
* **Iterator**: can walk the tree.
* **Flyweight**: terminal nodes that repeat (the same number, the same variable) can be shared.
* **Strategy**: swaps one algorithm. Interpreter evaluates a whole sentence made of many parts.
* **Command**: a command is one request. Interpreter can build a list of commands from a script.
* **Specification**: a small Interpreter, with `And`, `Or`, and `Not` as non-terminal nodes and the rules as leaves.

## JavaScript

* A tree can be plain objects such as `{ type: "add", left, right }`, and a function with a `switch` on `type` evaluates it. No class is needed. This is how JavaScript tools (Babel, ESLint) keep their syntax trees.
* `eval` and `new Function` interpret JavaScript itself, but run any code in the text. Do not use them with input from users. A small interpreter of your own only allows what the grammar allows.
* Closures give a short form: each node compiles into a function that takes the context, and the tree becomes one function.
* `JSON.parse` is a built-in interpreter for one small language.

## TypeScript

* A discriminated union of node types (`{ type: "num"; value: number } | { type: "add"; left: Expr; right: Expr }`) makes the checked `switch` complete: the compiler warns when a node type is not handled.
* A recursive type (`type Expr = ... | { left: Expr }`) describes the tree itself.
* `Record<string, number>` types the context, and `readonly` keeps the tree from changing after it is built.
