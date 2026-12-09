# The Ileto Project

> **CMSC 124 -- Concepts of Programming Languages** · University of the
> Philippines Visayas\
<<<<<<< HEAD
> A high-level, readability-first scripting language designed around an
> event-centric approach to programming. This repository contains a C#
> tree-walking interpreter for the implemented portion of Ileto,
> including its distinctive built-in musical literals.
=======
> A high-level, readability-first scripting language made for MIDI-oriented
> music programming and event-centric programming. This repository contains
> a C# tree-walking interpreter for the implemented portion of Ileto,
> including its built-in musical literals.
>>>>>>> c72c6a8 (Doc: edited the readme)

------------------------------------------------------------------------

## Project Information

  -----------------------------------------------------------------------
  Property                            Description
  ----------------------------------- -----------------------------------
  **Language**                        Ileto

  **Host language**                   C# / .NET 10

  **SDK configuration**               `global.json` requests SDK
                                      `10.0.100` with `latestFeature`
                                      roll-forward

  **Source extension**                `.teic`

<<<<<<< HEAD
  **Design direction**                High-level, readability-first,
                                      event-centric; explores an
                                      alternative to conventional
                                      event-handling boilerplate
=======
  **Design direction**                
                                    Ileto is a high-level, **readability-first scripting language made for MIDI-oriented
                                    music programming**. Its event-centric design makes musical pitches, intervals,
                                    durations, and reactions easier to express without conventional event-handling
                                    boilerplate.
>>>>>>> c72c6a8 (Doc: edited the readme)

  **Implemented scope**               Labs 0--4: scanning, parsing,
                                      evaluation, values, statements,
                                      variables, assignment, and lexical
                                      scope

  **Not yet implemented**             Lab 5: control flow and functions;
                                      event execution and related runtime
                                      behavior
  -----------------------------------------------------------------------

### Creators

-   Drew T. Cudiamat (`pojomo2`)
-   Jared Ramyll D. Chua (`ultramarine23`)

**Repository:**
[github.com/pojomo2/CMSC-124](https://github.com/pojomo2/CMSC-124)

## Table of Contents

1.  [Overview and Design Direction](#overview-and-design-direction)
2.  [Building and Running](#building-and-running)
3.  [Lexical Information](#lexical-information)
4.  [Grammar and Parse Output](#grammar-and-parse-output)
5.  [Semantics](#semantics)
6.  [Control Flow, Functions, and Events: Implementation
    Status](#control-flow-functions-and-events-implementation-status)
7.  [Native Functions](#native-functions)
8.  [Errors and Diagnostics](#errors-and-diagnostics)
9.  [Testing Conventions](#testing-conventions)
10. [Sample Code](#sample-code)
11. [Project Structure](#project-structure)
12. [Known Limitations](#known-limitations)
13. [Changelog](#changelog)

------------------------------------------------------------------------

## Overview and Design Direction

Ileto is conceived as a high-level language with a **readability-first
design philosophy** and an event-centric approach to programming. Its
broader design explores a different way of expressing events and
reactions, aiming to reduce the boilerplate commonly associated with
event handling in other languages.

A distinctive part of the language is its support for **musical values
as first-class literals**. In the implemented interpreter, pitches,
intervals, and durations can be written directly in source code and used
in supported expressions:

``` ileto
annotate Transpose a pitch up a major third
var tonic = @C4;
say tonic + &M3;        # @E4

{
    var tonic = @D4;    annotate This declaration shadows the outer tonic
    say tonic + &P5;    # @A4
}

say tonic;              # @C4
```

The interpreter is organized as a pipeline. Each stage has its own entry
point so it can be exercised independently:

``` text
source ──► Scanner ──► tokens ──► Parser ──► AST ──► Evaluator ──► output
            Lab 1                 Lab 2             Labs 3 and 4
```

The design description above expresses the language's broader direction.
The implementation status described throughout this document is
deliberately limited to the features currently supported by the
interpreter.

## Building and Running

### Prerequisites

-   .NET 10 SDK (see `global.json`)
-   Bash, or Git Bash on Windows
-   Python 3, for the test harness

Build the project:

``` bash
./build.sh
```

The build script publishes the application in Release configuration to
`build/`.

### Commands

  ---------------------------------------------------------------------------
  Command                     Description             Availability
  --------------------------- ----------------------- -----------------------
  `./run <file>`              Executes a source file. Lab 4
                              Only `say` statements   
                              produce output.         

  `./run --tokenize <file>`   Prints the token        Lab 1
                              stream.                 

  `./run --parse <file>`      Prints one parse tree   Lab 2
                              per top-level           
                              statement.              

  `./run --eval <file>`       Evaluates the file and  Lab 3
                              echoes the value of     
                              each top-level          
                              expression statement.   

  `./run`                     Starts the REPL.        Labs 1--4
  ---------------------------------------------------------------------------

Any unsupported argument combination prints a usage message to `stderr`
and exits with code `64`.

### Exit Codes

  -----------------------------------------------------------------------
                                      Code Meaning
  ---------------------------------------- ------------------------------
                                       `0` The program was accepted and
                                           ran successfully.

                                      `64` Invalid command-line usage.

                                      `65` The source was rejected before
                                           execution due to a lexical or
                                           syntax error.

                                      `70` Execution began but
                                           encountered a runtime error.
  -----------------------------------------------------------------------

Program output is written to `stdout`; diagnostics are written to
`stderr`.

### REPL

Running `./run` without arguments starts an interactive prompt (`>`).
The REPL shares one evaluator across input lines, so variables persist
between submissions.

A bare expression statement echoes its value:

``` ileto
> 2 + 3;
5
```

Statements must still end with `;`. When an error occurs, the REPL
prints the diagnostic and returns to the prompt; the session remains
active.

------------------------------------------------------------------------

## Lexical Information

### Keywords

The scanner recognizes the following reserved words. Recognition by the
scanner does not necessarily mean that a keyword has parser or evaluator
support; implementation status is noted in the relevant sections.

  -----------------------------------------------------------------------
  Category                Keywords                Meaning / status
  ----------------------- ----------------------- -----------------------
  Special values          `Yea`, `Nay`, `Nil`     Boolean true, boolean
                                                  false, and absence of a
                                                  value

  Declarations            `var`, `const`, `func`, Variable declaration;
                          `requite`               the remaining keywords
                                                  are not implemented
                                                  beyond scanning

  Logic and membership    `and`, `or`, `not`,     Logical and
                          `in`, `is`              membership/type
                                                  operators; only `not`
                                                  is parsed and evaluated

  Control flow            `provided`, `yet`,      Conditional and loop
                          `otherwise`, `whilst`,  constructs; scanned
                          `for`, `amongst`,       only
                          `desist`, `proceed`     

  Events                  `proclamation`,         Event declaration,
                          `proclaim`, `upon`,     publication, and
                          `observe`               listener-related
                                                  constructs; scanned
                                                  only

  Output                  `say`                   Prints a value
  -----------------------------------------------------------------------

Identifiers are case-sensitive. They begin with a letter or underscore
and may continue with letters, digits, or underscores. Reserved words
cannot be used as identifiers. There is no documented identifier length
limit.

### Operators

The following table distinguishes operators that are parsed and
evaluated from those that are only recognized lexically.

  -----------------------------------------------------------------------
  Operator(s)             Meaning                 Status
  ----------------------- ----------------------- -----------------------
  `+`, `-`, `*`, `/`      Arithmetic              Parsed and evaluated

  `//`, `%`               Integer division and    Scanned only
                          modulo                  

  `==`, `!=`, `<`, `<=`,  Equality and comparison Parsed and evaluated
  `>`, `>=`                                       

  `!`, `not`              Logical negation        Parsed and evaluated

  `&&`, `and`, `||`, `or` Logical conjunction and Scanned only
                          disjunction             

  `=`                     Assignment              Parsed and evaluated

  `+=`, `-=`, `*=`, `/=`, Compound assignment     Scanned only
  `//=`, `%=`                                     
  -----------------------------------------------------------------------

The implemented parser's precedence and associativity are specified in
[Grammar and Parse Output](#grammar-and-parse-output). The precedence
table below describes the broader operator inventory; it should not be
read as evidence that every listed operator is implemented.

  -----------------------------------------------------------------------
  Operator family         Operators               Associativity /
                                                  precedence in the
                                                  language design
  ----------------------- ----------------------- -----------------------
  Assignment              `=`, `+=`, `-=`, `*=`,  Assignment is
                          `/=`, `//=`, `%=`       right-associative;
                                                  compound assignment is
                                                  not implemented

  Equality                `==`, `!=`              Left-associative

  Comparison              `<`, `<=`, `>`, `>=`    Left-associative

  Additive                `+`, `-`                Left-associative

  Multiplicative          `*`, `/`, `//`, `%`     Left-associative

  Unary                   `-`, `!`, `not`         Right-associative
  -----------------------------------------------------------------------

### Literals

  -----------------------------------------------------------------------
  Kind              Syntax            Example           Runtime
                                                        representation /
                                                        status
  ----------------- ----------------- ----------------- -----------------
  Integer           Digits            `42`              64-bit `long`

  Floating-point    Digits, decimal   `3.14`            `double`
  number            point, digits                       

  String            Double-quoted     `"hello"`         `string`;
                    text                                supports `\n`,
                                                        `\t`, `\r`, `\"`,
                                                        and `\\`

  Boolean           `Yea`, `Nay`      `Yea`             `bool`

  Nil               `Nil`             `Nil`             `null`

  Pitch             `@` + note        `@C#4`, `@Bb3`    `Pitch`
                    letter + optional                   
                    `#`/`b` + octave                    

  Interval          `&` + quality     `&M3`, `&P8`,     `Interval`
                    (`d`, `m`, `P`,   `&d5`             
                    `M`, `A`) + size                    

  Duration          Integer + `~` +   `1~4`             `Duration`
                    denominator                         

  Character         Single-quoted     `'a'`             Scanned only; not
                    character                           a supported
                                                        runtime value
  -----------------------------------------------------------------------

Pitch octaves range from `-1` through `9`, and pitches must fall within
MIDI range `0–127`. Duration denominators are restricted to `1`, `2`,
`4`, `8`, `16`, `32`, and `64`. Invalid pitch, interval, or duration
literals are lexical errors.

### Comments

  -----------------------------------------------------------------------
  Form                                Behavior
  ----------------------------------- -----------------------------------
  `# ...`                             Line comment

  `annotate ...`                      Line comment; everything after
                                      `annotate` on the line is discarded

  `// ...`                            Usually a line comment. When code
                                      precedes it and the remainder of
                                      the line contains a `;`, it is
                                      treated as the `//` operator. A
                                      `//` followed by `expect` is always
                                      treated as a test-harness comment.

  `/# ... #/`                         Block comment; nesting is not
                                      supported
  -----------------------------------------------------------------------

The implemented block-comment delimiters are `/#` and `#/`. The
`/* ... */` form is not the implemented syntax.

Whitespace is insignificant. Statements end with semicolons (`;`),
blocks use braces (`{}`), and grouping uses parentheses (`()`).

### Token Output Format

The `--tokenize` command prints one token per line. For example:

``` text
line 1 : Found VAR [lexeme: var, literal: n/a]
line 1 : Found TRUE [lexeme: Yea, literal: n/a]
```

The format is:

``` text
line <n> : Found <TYPE> [lexeme: <text>, literal: <value or n/a>]
```

A final `EOF` token is always printed. The scanner stops at the first
lexical error, so a file reports at most one lexical error.

------------------------------------------------------------------------

## Grammar and Parse Output

The parser is a hand-written **recursive descent parser**, with one
method per grammar rule. Precedence is encoded by stratifying the rules,
and left-associativity is implemented using repetition.

The following is the grammar currently implemented:

``` ebnf
program     → declaration* EOF ;

declaration → varDecl | statement ;
varDecl     → "var" IDENTIFIER ( "=" expression )? ";" ;

statement   → sayStmt | block | exprStmt ;
sayStmt     → "say" expression ";" ;
block       → "{" declaration* "}" ;
exprStmt    → expression ";" ;

expression  → assignment ;
assignment  → IDENTIFIER "=" assignment | equality ;
equality    → comparison ( ( "!=" | "==" ) comparison )* ;
comparison  → term ( ( ">" | ">=" | "<" | "<=" ) term )* ;
term        → factor ( ( "-" | "+" ) factor )* ;
factor      → unary ( ( "/" | "*" ) unary )* ;
unary       → ( "!" | "not" | "-" ) unary | primary ;
primary     → INTEGER | DOUBLE | STRING | PITCH | INTERVAL | DURATION
            | "Yea" | "Nay" | "Nil" | IDENTIFIER | "(" expression ")" ;
```

Precedence, from lowest to highest:

1.  Assignment (right-associative)
2.  Equality
3.  Comparison
4.  Addition and subtraction
5.  Multiplication and division
6.  Unary operators (right-associative)
7.  Primary expressions

For example, `1 - 2 - 3` groups as `(1 - 2) - 3`, while `2 + 3 * 4`
groups as `2 + (3 * 4)`.

### Abstract Syntax Tree

The AST uses the visitor pattern. `Expr` and `Stmt` are generated by
`tool/GenerateAst.cs`. Operators are retained as full tokens so runtime
diagnostics can include source line information.

  Node                Fields
  ------------------- ----------------------------------
  `Expr.Literal`      `Value`
  `Expr.Unary`        `Operator`, `Right`
  `Expr.Binary`       `Left`, `Operator`, `Right`
  `Expr.Grouping`     `Expression`
  `Expr.Variable`     `Name`
  `Expr.Assign`       `Name`, `Value`
  `Stmt.Expression`   `Expr`
  `Stmt.Print`        `Expression` (`say` statement)
  `Stmt.Var`          `Name`, `Initializer` (nullable)
  `Stmt.Block`        `Statements`

### Parse Output Format

The `--parse` command prints a prefix, parenthesized representation,
with one line per top-level statement.

  Source                    Parse output
  ------------------------- -----------------------------
  `2 + 3 * 4;`              `(+ 2 (* 3 4))`
  `(2 + 3) * 4;`            `(* (group (+ 2 3)) 4)`
  `!!Nay;`                  `(! (! false))`
  `@C4 + &M3 == @E4;`       `(== (+ @C4 &M3) @E4)`
  `say 5;`                  `(say 5)`
  `var a;` / `var a = 1;`   `(var a)` / `(var a 1)`
  `a = 2;`                  `(= a 2)`
  `{ var a = 1; say a; }`   `(block (var a 1) (say a))`

Literal formatting in parse output is fixed by the parser tests:

-   Groupings print as `(group <expr>)`.
-   Integers print plainly (`42`); doubles always include a decimal
    point (`2.0`, `2.5`).
-   Strings are quoted (`"hi"`); booleans print as `true` or `false`;
    `Nil` prints as `nil`.
-   Pitches, intervals, and durations retain their source spelling
    (`@C4`, `&M3`, `1~4`).
-   Operators print using their source lexeme.

### Syntax Errors and Recovery

When a syntax error occurs, the parser reports it and synchronizes
before continuing. Synchronization consumes at least one token, then
discards tokens until just after a semicolon or until it reaches one of
these declaration/statement-starting keywords:

`var`, `const`, `func`, `for`, `provided`, `whilst`, `say`, `requite`.

This allows a single file to report multiple syntax errors. If any
syntax error occurs, the program does not execute and exits with code
`65`.

Assignment targets are validated after parsing the left-hand side, so an
expression such as `1 = 2;` is rejected.

------------------------------------------------------------------------

## Semantics

### Values and Types

Runtime values are stored as C# `object?` values and distinguished using
pattern matching.

  -----------------------------------------------------------------------
  Ileto value                         C# representation
  ----------------------------------- -----------------------------------
  Integer                             `long`

  Floating-point number               `double`

  String                              `string` (scanner construction uses
                                      `StringBuilder`, converted on use)

  Boolean                             `bool`

  `Nil`                               `null`

  Pitch                               `Pitch`

  Interval                            `Interval`

  Duration                            `Duration`
  -----------------------------------------------------------------------

Musical values are represented by validated value objects.

### Value Printing

The evaluator uses the following output conventions for `say`, `--eval`,
and the REPL:

  -----------------------------------------------------------------------
  Value                               Printed form
  ----------------------------------- -----------------------------------
  Integer                             Bare number, e.g. `5`

  Double                              Shortest round-trip representation,
                                      retaining `.0` for whole values
                                      (`2.0`, `2.5`)

  String                              Text without quotation marks

  Boolean                             `true` / `false`

  `Nil`                               `nil`

  Pitch, interval, duration           Source spelling, e.g. `@E4`, `&M3`,
                                      `1~4`
  -----------------------------------------------------------------------

Note that `--parse` prints strings with quotes, while evaluation prints
them without quotes.

### Truthiness

Only **`Nay` and `Nil` are falsey**. Every other value is truthy,
including `0`, `0.0`, and the empty string (`""`). This rule is
implemented centrally in `IsTruthy`.

### Operator Semantics

  -----------------------------------------------------------------------
  Operator                Accepted operands       Result
  ----------------------- ----------------------- -----------------------
  Unary `-`               Number                  Negated number

  `!` / `not`             Any value               Boolean, using
                                                  truthiness

  `+`                     Integer + integer;      Numeric sum or string
                          numeric mixed/double    concatenation
                          operands; string +      
                          string                  

  `+`                     Pitch + interval;       Pitch, interval, or
                          interval + pitch;       duration
                          interval + interval;    
                          duration + duration     

  `-`                     Numbers; pitch −        Number, pitch, or
                          interval; interval −    interval
                          interval                

  `*`, `/`                Numbers only            Number

  `<`, `<=`, `>`, `>=`    Numbers only            Boolean

  `==`, `!=`              Any pair of values      Boolean
  -----------------------------------------------------------------------

Additional rules:

-   **Integer and double arithmetic:** operations on two integers remain
    integer operations. Thus, `7 / 2` evaluates to `3`, truncating
    toward zero. If either operand is a double, the result is promoted
    to `double`.
-   **String addition:** `+` concatenates only two strings. An
    expression such as `"a" + 1` produces a runtime error; there is no
    implicit string coercion.
-   **Equality:** values of different types compare as unequal rather
    than producing a type error. For example, `1 == "1"` is `false`.
    String equality compares string values.
-   **Nil arithmetic:** using `Nil` in arithmetic is a runtime error
    (for example, `Attempt to perform addition on null`).
-   **Division by zero:** integer division by zero is a runtime error
    (`Cannot divide by zero.`). Infinite or NaN double results are
    rejected with `Double result out of range.`.
-   **Overflow:** integer overflow is a runtime error
    (`Integer overflow.`).
-   **Evaluation order:** the left operand is evaluated before the right
    operand.

### Scope and Bindings

Ileto currently supports mutable variables and nested lexical scopes.

  -----------------------------------------------------------------------
  Property                            Behavior
  ----------------------------------- -----------------------------------
  Declaration                         `var x;` or `var x = expression;`

  Mutability                          Variables are mutable.

  Assignment                          `x = value` is an expression that
                                      returns the assigned value; chained
                                      assignment is supported
                                      (`a = b = 1`).

  Uninitialized variable              Holds `Nil`.

  Redeclaration in the same scope     Allowed; replaces the existing
                                      binding.

  Assignment to undeclared name       Runtime error; assignment does not
                                      create a binding.

  Undefined name                      Runtime error, exit code `70`:
                                      `Undefined variable 'x'.`

  Scope rule                          Static (lexical); each `{}` block
                                      creates a nested scope.

  Shadowing                           The innermost binding takes
                                      precedence. The outer binding
                                      becomes visible again after the
                                      block ends.

  Initializer scope                   An initializer such as `var x = x;`
                                      is evaluated before the new binding
                                      is defined, so it can refer to an
                                      outer `x`.
  -----------------------------------------------------------------------

The `Environment` stores a dictionary and a link to its enclosing
environment:

-   `Define` writes to the current scope only; it does not search
    enclosing scopes.
-   `Get` and `Assign` search outward through the enclosing environments
    and report `Undefined variable` if no matching name exists.

Example:

``` ileto
var a = 1;
{
    var b = 2;
    {
        a = a + b;    annotate Assignment reaches two scopes outward
        say a;        # 3
    }
    say b;            # 2
}
say a;                # 3
```

`ExecuteBlock` switches the evaluator to the block's environment and
restores the previous environment in a `finally` block. Consequently, a
runtime error inside a block does not leave the REPL stranded in the
wrong scope.

A variable becomes visible when its declaration executes and remains
visible until the end of its block. Its type is determined at runtime
and can change when its value changes. Global bindings persist for the
duration of a file run or REPL session; block-local bindings belong to
that block's activation. Since functions and closures are not
implemented, no function can capture a local binding.

### File Mode, REPL, and `--eval`

  -----------------------------------------------------------------------------
  Behavior          `./run <file>`    `./run --eval <file>`   REPL
  ----------------- ----------------- ----------------------- -----------------
  Bare expression   Evaluated; value  Evaluated; value        Evaluated; value
  statement         discarded         printed                 printed

  `say` statement   Prints value      Prints value            Prints value

  Runtime error     Diagnostic to     Diagnostic to `stderr`; Diagnostic
                    `stderr`; exit    exit `70`               printed; prompt
                    `70`                                      returns
  -----------------------------------------------------------------------------

All three modes use the same `Evaluator`.

------------------------------------------------------------------------

## Control Flow, Functions, and Events: Implementation Status

The language design includes conditionals, loops, functions, and
event-related constructs. These are part of the broader Ileto
vocabulary, but **they are not implemented in the current interpreter**.

  -----------------------------------------------------------------------
  Feature                 Syntax / keywords       Current status
  ----------------------- ----------------------- -----------------------
  Conditional statements  `provided`,             Keywords scanned; no
                          `yet provided`,         parser or evaluator
                          `otherwise`             support

  `while` loops           `whilst`                Keyword scanned only

  `for` loops             `for`                   Keyword scanned only

  Foreach loops           `amongst`               Keyword scanned only

  Loop control            `desist`, `proceed`     Keywords scanned only

  Logical conjunction /   `and`, `or`, `&&`, `||` Tokens scanned only;
  disjunction                                     not in the implemented
                                                  grammar

  Functions and calls     `func`, `requite`       Not implemented

  Closures                ---                     Not implemented

  Events                  `proclamation`,         Keywords scanned only;
                          `proclaim`, `upon`,     no event runtime
                          `observe`               

  Native functions        ---                     None implemented
  -----------------------------------------------------------------------

Because function calls and closures do not exist in the current
implementation, lexical versus dynamic scope can only be discussed or
demonstrated through nested blocks. The implemented block-scope behavior
is lexical.

------------------------------------------------------------------------

## Native Functions

There are currently no native functions. The only built-in output
mechanism is the `say` statement.

------------------------------------------------------------------------

## Errors and Diagnostics

### Error Categories

  -----------------------------------------------------------------------------
  Failure                    Phase                                    Exit code
  -------------------------- --------------------- ----------------------------
  Unexpected character,      Lexical                                       `65`
  invalid escape,                                  
  unterminated string or                           
  comment, invalid                                 
  pitch/interval/duration,                         
  integer literal out of                           
  range                                            

  Missing `;`, `)`, or `}`,  Syntax                                        `65`
  missing variable name,                           
  invalid assignment target,                       
  expression expected                              

  Type error, `Nil`          Runtime                                       `70`
  arithmetic, division by                          
  zero, overflow, undefined                        
  variable                                         

  Invalid command-line       Command line                                  `64`
  arguments                                        
  -----------------------------------------------------------------------------

### Message Examples

Diagnostics are written to `stderr`. Representative formats include:

``` text
[line 3] Error at ';': Expected an expression.
[line 1] Error: Unexpected character.
Undefined variable 'y'.
[line 1]
```

The first two examples illustrate syntax and lexical diagnostics; the
latter two illustrate the runtime message and its associated line
information.

Host-language exceptions are not intended to escape to the top level.
Runtime failures are represented by `RuntimeError` exceptions and caught
centrally by `Evaluator.Interpret`.

------------------------------------------------------------------------

## Testing Conventions

Tests use the course harness (`run_tests.py`, version `1.1`). Each test
file has a 15-second timeout.

Download the harness and build the project:

``` bash
curl -sSL https://raw.githubusercontent.com/WhiteLicorice/cmsc-124-harness/v1.1/run_tests.py -o run_tests.py
./build.sh
```

Run an individual lab's tests:

``` bash
python3 run_tests.py tests/lab1
```

Repeat for the available test folders, `tests/lab0` through
`tests/lab4`.

### Test Coverage

  -----------------------------------------------------------------------
  Folder            Flag              Mode              Coverage
  ----------------- ----------------- ----------------- -----------------
  `tests/lab0`      `--tokenize`      Sidecar           Onboarding test

  `tests/lab1`      `--tokenize`      Sidecar           Keywords,
                                                        literals
                                                        (including
                                                        musical
                                                        literals),
                                                        strings,
                                                        comments, line
                                                        numbers, lexical
                                                        errors

  `tests/lab2`      `--parse`         Sidecar           Expressions,
                                                        precedence,
                                                        associativity,
                                                        grouping, unary
                                                        expressions,
                                                        musical literals,
                                                        statements,
                                                        syntax errors

  `tests/lab3`      `--eval`          Inline            Numeric
                                                        operations,
                                                        strings, logic,
                                                        truthiness,
                                                        equality, values,
                                                        music, expression
                                                        echo, runtime
                                                        errors

  `tests/lab4`      None              Inline            Bindings,
                                                        assignment,
                                                        scopes, output,
                                                        music, runtime
                                                        errors
  -----------------------------------------------------------------------

Inline tests use these annotations:

-   `// expect:`
-   `// expect runtime error:`
-   `// expect error:`
-   `// expect nothing`

Error annotations contain the message text only, without the `[line N]`
prefix. There is one error expectation per file.

The GitHub Actions workflow at `.github/workflows/test.yml` builds the
project and runs all five test folders on every push.

------------------------------------------------------------------------

## Sample Code

The following example uses features supported by the current
interpreter:

``` ileto
annotate A small example of variables, blocks, and musical values
var tonic = @C4;
var third = &M3;

say tonic + third;

{
    var tonic = @D4;
    say tonic + &P5;
}

say tonic;
```

Output:

``` text
@E4
@A4
@C4
```

------------------------------------------------------------------------

## Project Structure

``` text
CMSC-124/
├── Program.cs              # CLI entry point, REPL, error reporting, exit codes
├── Interpreter.csproj      # .NET 10 project
├── build.sh                # Build script
├── run                     # Application launcher
├── src/
│   ├── Scanner/            # Scanner.cs, Token.cs, TokenType.cs
│   ├── Parser/             # Parser.cs, Expr.cs, Stmt.cs
│   ├── Evaluator/          # Evaluator.cs, Environment.cs,
│   │                       # arithmetic operation implementations
│   ├── Types/              # Pitch.cs, Interval.cs, Duration.cs
│   ├── Utilities/          # AstPrinter.cs, TokenPrinter.cs
│   └── RuntimeError.cs
├── tool/
│   └── GenerateAst.cs      # Generates Expr and Stmt
├── tests/
│   ├── lab0/
│   ├── lab1/
│   ├── lab2/
│   ├── lab3/
│   └── lab4/
└── .github/
    └── workflows/
        └── test.yml
```

------------------------------------------------------------------------

## Known Limitations

-   **Lab 5 is not implemented.** Conditional statements, loops,
    functions, function calls, and return behavior are not available.
-   **Event handling is not implemented.** Event-related keywords are
    recognized by the scanner but have no parser or runtime behavior.
-   **Some operators are scanned but not parsed:** `//`, `%`, compound
    assignment operators, `and`, `or`, `&&`, and `||`.
-   `const`, `in`, `is`, character literals, brackets (`[]`), and event
    keywords are recognized lexically but are not implemented as
    language features.
-   Arrays and modules are not implemented.
-   Multi-line comments use `/# ... #/`; nested block comments are not
    supported.
-   Undefined variables are detected at runtime rather than statically.
-   The scanner stops at the first lexical error, so only one lexical
    error is reported per file.
-   Interval and duration arithmetic is limited to the operand
    combinations listed under [Operator Semantics](#operator-semantics);
    unsupported combinations produce runtime errors.

------------------------------------------------------------------------

## Changelog

This changelog records the progression of the implementation. It
describes completed work, not a claim that every part of the broader
language design is available.

  -----------------------------------------------------------------------
  Activity                            Changes
  ----------------------------------- -----------------------------------
  Lab 0                               Initial project setup and
                                      onboarding test.

  Lab 1                               Implemented scanning, token
                                      definitions and output, keywords,
                                      identifiers, literals, musical
                                      literal validation, comments, and
                                      lexical diagnostics.

  Lab 2                               Implemented the recursive descent
                                      parser, expression and statement
                                      AST nodes, precedence and
                                      associativity, parse-tree output,
                                      and syntax-error recovery.

  Lab 3                               Implemented evaluation of
                                      expressions, runtime values,
                                      arithmetic and comparison behavior,
                                      truthiness, equality, musical-value
                                      operations, and `--eval` expression
                                      echo.

  Lab 4                               Implemented variable declarations,
                                      assignment, environments, nested
                                      lexical scopes, shadowing, block
                                      execution, file execution, and the
                                      persistent REPL evaluator.

  Lab 5                               Control flow and functions remain
                                      unimplemented in the current
                                      version. The corresponding keywords
                                      are recognized where specified, but
                                      no parser or evaluator support is
                                      provided.
  -----------------------------------------------------------------------
