using System;
using System.IO;
using System.Collections.Generic;
using Ileto.Debug;
using Ileto.Took;

namespace Ileto;


public class Program
{
    // the evaluator is part of the global environment;
    // constructed once and used throughout the program
    private static readonly Evaluator evaluator = new Evaluator();
    
    static bool HadError = false;
    static bool HadRuntimeError = false;

    static void Main(string[] args)
    {
        /* 
        the argument [args] represents the list of strings entered after ./run,
        split by whitespace

        the proper syntax of invoking ./run is as follows:
        ./run [--tokenize | --parse | --eval] <file>
        */

        if (args.Length == 0)
        {
            RunPrompt();
        }
        else if (args.Length == 2 && args[0] == "--tokenize")
        {
            RunTokenizeFile(args[1]);
        }
        else if (args.Length == 2 && args[0] == "--parse")
        {
            RunParseFile(args[1]);
        }
        else if (args.Length == 2 && args[0] == "--eval")
        {
            RunEvaluateFile(args[1]);
        }
        else if (args.Length == 1 && !args[0].StartsWith("--"))
        {
            RunFile(args[0]);
        }
        else
        {
            Console.Error.WriteLine(
                "Usage: ./run [--tokenize | --parse | --eval] <file>");
            System.Environment.Exit(64);
        }
    }

    /* {r} 
    - Entry point into Scanner.cs
    - Implemented in Lab 1
    - Can be run in isolation via --tokenize flag
    */
    public static void RunTokenizeFile(string path)
    {
        string source = File.ReadAllText(path);
        var tokens = new Scanner(source).ScanTokens();
        new TokenPrinter().PrintTokens(tokens);

        if (HadError)
            System.Environment.Exit(65);
    }


    /* {o}
    - Entry point into Parser.cs
    - Implemented in Lab 2
    - Can be run in isolation via --parse flag
    */ 
    public static void RunParseFile(string stringPath)
    {
        string source = File.ReadAllText(stringPath);
        var tokens = new Scanner(source).ScanTokens();
        var parser = new Parser(tokens);

        List<Stmt> statements = parser.Parse();

        if (HadError)
        {
            System.Environment.Exit(65);
        }
            

        var printer = new AstPrinter();

        foreach (Stmt statement in statements)
        {
            Console.WriteLine(printer.Print(statement));
        }
    }

    /* {y}
    - Entry point into Evaluator.cs
    - Implemented in Lab 3
    - Can be run in isolation via --eval flag
    */
    public static void RunEvaluateFile(string path)
    {
        /* 
        --eval differs from regular ./run in that it does
        not deal with statements, only literal expressions;
        
        also, outputs are printed automatically without a
        print statement
        */
        string source = File.ReadAllText(path);
        var tokens = new Scanner(source).ScanTokens();
        var parser = new Parser(tokens);
        List<Stmt> statements = parser.Parse();

        // exit early if a static error was found
        if (HadError)
            System.Environment.Exit(65);
        
        evaluator.Interpret(statements, echoTopLevelExpressions: true);

        if (HadRuntimeError)
            System.Environment.Exit(70);
    }

    private static void RunFile(string path)
    {
        string source = File.ReadAllText(path);
        var scanner = new Scanner(source);
        var tokens = scanner.ScanTokens();

        if (HadError)
            System.Environment.Exit(65);

        var parser = new Parser(tokens);
        List<Stmt> statements = parser.Parse();

        if (HadError)
            System.Environment.Exit(65);

        evaluator.Interpret(statements);

        if (HadRuntimeError)
            System.Environment.Exit(70);
    }


    /* {gray}
    - Entry point into the REPL/interactive mode
    - Runs lines typed into the CLI one-by-one
    */
    static void RunPrompt()
    {
        for (;;)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null) break;
            Run(line);
            HadError = false;
        }
    }


    /* {gray}
    - Runs the script at source, like what a PL is supposed to do
    - Triggered by ./run with no flags
    */
    private static void Run(string source)
    {
        // (!!) implement this in Lab 4, so not yet {white,0}
        
        // convert the raw code into tokens via the scanner
        // Scanner scanner = new Scanner(source);
        // List<Token> tokens = scanner.ScanTokens();
        // if (HadError) return;

        // // convert the tokens into AST form via the parser
        // Parser parser = new Parser(tokens);
        // Expr? expression = parser.Parse();
        // if (HadError || expression is null) return;

        // // walk the resulting ASTs via the evaluator
        // evaluator.Interpret(expression);

        Scanner scanner = new Scanner(source);
        List<Token> tokens = scanner.ScanTokens();

        if (HadError) return;

        Parser parser = new Parser(tokens);
        List<Stmt> statements = parser.Parse();

        if (HadError) return;
        evaluator.Interpret(statements, echoTopLevelExpressions: true);
    }


    /* {v}
    Set of methods that comprise the language's error system
    Errors are caught here instead of letting them rise to C#'s error handler
    */

    /*
    Error overload called by the scanner, which takes a line # 
    and a message, and REPORTS it to the console
    */
    public static void Error(int line, string message)
    {
        Report(line, "", message);
    }

    /*
    Error overload called by the parser, which takes the additional
    information from the token and REPORTS that to the console
    */
    public static void Error(Token token, string message)
    {
        if (token.Type == TokenType.EOF)
        {
            Report(token.Line, " at end", message);
        } 
        else
        {
            Report(token.Line, " at '" + token.Lexeme + "'", message);
        }
    }

    /*
    Error method called by the evaluator, which takes a RuntimeError
    and REPORTS that to the console
    */
    public static void RuntimeError(RuntimeError error)
    {
        Console.Error.WriteLine($"{error.Message}\n[line {error.Token.Line}]");
        HadRuntimeError = true;
    }

    /*
    the method that actually writes the error to the console and 
    sets the HadError flag to true
    */
    private static void Report(int line, string where, string message)
    {
        Console.Error.WriteLine("[line " + line + "] Error" + where + ": " + message);
        HadError = true;
    }


}


