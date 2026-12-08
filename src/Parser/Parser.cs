using System.Linq.Expressions;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Security.Principal;
using System.Text.Json;
using System.Text.RegularExpressions;
using Ileto.Took;

namespace Ileto;

// Class: Parser.cs {gray}
/*
Convert a list of tokens into an abstract syntax tree (AST) representation 
of the program.

Implements each grammar rule as a method, which recursively calls other 
methods to parse sub-expressions and constructs the AST nodes accordingly.
*/


class Parser
{
    /* {r, 1}
    empty sentinel class used to unwind the parser upon error,
    without throwing an actual exception that would terminate the program;
    completely internal and not exposed to the main Program.cs class itself
    */
    private class ParseError : Exception { }

    // list of input tokens to parse & the current token being parsed
    private readonly List<Token> _tokens;
    private int _current = 0;

    public Parser(List<Token> tokens)
    {
        _tokens = tokens;
    }

    // -> entry point that initiates parsing {o}
    //This parses a series of statements, as many as it can find until it hits the end of he input. 

    public List<Stmt> Parse()
    {
        var statements = new List<Stmt>();

        while (!IsAtEnd())
        {
            Stmt? declaration = Declaration();
            if (declaration != null)
                statements.Add(declaration);

        }
        return statements;
    }


    // -> method impl's of grammar rules {y}
    private Expr Expression()
    {
        /* 
        the value returned here isnt actually just one Expr,
        but rather the root of a tree of Expr nodes that represents
        the entire expression being parsed, which is obtained through
        recursive calls inside Equality() and further down
        */
        return Assignment();
    }

    //This is the declaration rule in the grammar. 
    //The top level of a program is now a list of declarations
    private Stmt? Declaration()
    {
        try {
            if (Match(TokenType.VAR)) return VarDeclaration();

            return Statement();
        } catch (ParseError)
        {
            Synchronize();
            return null;
        }
    }


    //This func is used to parse through statements 
    private Stmt Statement()
    {
        if (Match(TokenType.SAY))
            return PrintStatement();
        if (Match(TokenType.LEFT_BRACE))
            return new Stmt.Block(Block());
        
        return ExpressionStatement();
    }

    //This func parses an expression followed by a semicolon and wraps it in a statement AST node
    private Stmt ExpressionStatement()
    {
        Expr expr = Expression();
        Consume(TokenType.SEMICOLON, "Expect ';' after expression.");
        return new Stmt.Expression(expr);
    }

    private List<Stmt> Block()
    {
        List<Stmt> statements = new List<Stmt>();

        while(!Check(TokenType.RIGHT_BRACE) && !IsAtEnd())
        {
            Stmt? declaration = Declaration();
            if (declaration != null)
                statements.Add(declaration);
        }

        Consume(TokenType.RIGHT_BRACE, "Expect '}' after block.");

        return statements;

    }

    private Expr Assignment()
    {
        Expr expr = Equality();

        if (Match(TokenType.EQUAL))
        {
            Token equals = Previous();
            Expr value = Assignment();

            if(expr is Expr.Variable variable)
            {
                Token name = variable.Name;
                return new Expr.Assign(name, value);
            }

            LogParseError(equals, "Invalide assignment target.");
        }

        return expr;
    }


    //This func parses an expression after print, requires the semicolon
    //and then returns an AST node containing that expression

    private Stmt PrintStatement()
    {
        Expr value = Expression();
        Consume(TokenType.SEMICOLON, "Expect ';' after value.");
        return new Stmt.Print(value);
    }


    //When the parser matches a var token, it branches to this function
    //Checks if it has an '=' and ';'
    //Then consumes the variable declaration

    /* Reference from the book:
    The parser has already matched the var token, so next it requires and consumes an identifier
    token for the variable name.
    Then, if it sees an = token, it knows there is an initializer expression and parses
    it. Otherwise, it leaves the initializer null. Finally, it consumes the required
    semicolon at the end of the statement. All this gets wrapped in a Stmt.Var syntax
    tree node and we’re groovy.
    */
    private Stmt VarDeclaration()
    {
        Token name = Consume(TokenType.IDENTIFIER, "Expect variable name.");

        Expr? initializer = null;
        if (Match(TokenType.EQUAL))
        {
            initializer = Expression();
        }

        Consume(TokenType.SEMICOLON, "Expect ';' after the varaible declaration.");
        return new Stmt.Var(name, initializer);
    }

    private Expr Equality()
    {
        Expr expr = Comparison();

        while (Match(TokenType.BANG_EQUAL, TokenType.EQUAL_EQUAL))
        {
            Token op = Previous();
            Expr right = Comparison();
            expr = new Expr.Binary(expr, op, right);
        }

        return expr;
    }

    private Expr Comparison()
    {
        Expr expr = Term();

        while (Match(
            TokenType.GREATER,
            TokenType.GREATER_EQUAL,
            TokenType.LESS,
            TokenType.LESS_EQUAL
        ))
        {
            Token op = Previous();
            Expr right = Term();
            expr = new Expr.Binary(expr, op, right);
        }

        return expr;
    }

    private Expr Term()
    {
        Expr expr = Factor();

        while (Match(
            TokenType.MINUS,
            TokenType.PLUS
        ))
        {
            Token op = Previous();
            Expr right = Factor();
            expr = new Expr.Binary(expr, op, right);
        }

        return expr;

    }

    private Expr Factor()
    {
        Expr expr = Unary();

        while (Match(
            TokenType.SLASH,
            TokenType.STAR
        ))
        {
            Token op = Previous();
            Expr right = Unary();
            expr = new Expr.Binary(expr, op, right);
        }

        return expr;
    }

    private Expr Unary()
    {
        if (Match(
            TokenType.NOT,
            TokenType.MINUS
        ))
        {
            Token op = Previous();
            Expr right = Unary();
            return new Expr.Unary(op, right);
        }

        return Primary();
    }

    private Expr Primary()
    {
        if (Match(TokenType.FALSE)) return new Expr.Literal(false);
        if (Match(TokenType.TRUE)) return new Expr.Literal(true);
        if (Match(TokenType.NIL)) return new Expr.Literal(null);

        if (Match(
            TokenType.INTEGER,
            TokenType.DOUBLE, 
            TokenType.STRING, 
            TokenType.INTEGER, 
            TokenType.PITCH,
            TokenType.INTERVAL,
            TokenType.DURATION
        ))
        {
            return new Expr.Literal(Previous().Literal);
        }

        if (Match(TokenType.IDENTIFIER))
        {
            return new Expr.Variable(Previous());
        }

        if (Match(TokenType.LEFT_PAREN))
        {
            Expr expr = Expression();
            Consume(TokenType.RIGHT_PAREN, "Expect ')' after expression.");
            return new Expr.Grouping(expr);
        }

        /*
        Primary() has a special case where it can throw a ParseError if nothing
        can be matched even in this lowest level of the grammar, which is then 
        caught in Parse() and results in null being returned
        */
        throw LogParseError(Peek(), "Expected an expression.");
    }


    // -> utility methods for parsing tokens {b}
    /*
    does a lookahead to see if the current token matches any of the given types,
    and if so, consumes the token and returns true, otherwise returns false
    */
    private bool Match(params TokenType[] types)
    {
        foreach (TokenType type in types)
        {
            if (Check(type))
            {
                Advance();
                return true;
            }
        }

        return false;
    }

    /*
    just consumes and returns the current token if it matches 
    the expected type, otherwise throws a parse error
    */
    private Token Consume(TokenType type, string message)
    {
        if (Check(type))
        {
            return Advance();
        }
        else
        {
            var parseErr = LogParseError(Peek(), message);
            throw parseErr;
        }
    }

    /*
    Consume() but without throwing an error if the token doesn't match;
    used for optional tokens; doesnt consume the token if mismatched
    */
    private bool Check(TokenType type)
    {
        if (IsAtEnd()) return false;
        return Peek().Type == type;
    }

    /*
    Advances the token stream by one position, effectively "consuming" 
    it and returns the consumed token
    */
    private Token Advance()
    {
        if (!IsAtEnd()) _current++;
        return Previous();
    }

    /*
    Checks if parser has reached EOF, self-explanatory
    */
    private bool IsAtEnd()
    {

        if (_tokens.Count == 0)
        {
            return true;
        }

        return _current >= _tokens.Count ||
           _tokens[_current].Type == TokenType.EOF;
    }

    /*
    Returns the current token without consuming anything
    */
    private Token Peek()
    {
        if (IsAtEnd())
        {
            return _tokens[_tokens.Count - 1];
        }

        return _tokens[_current];
    }

    /*
    Returns the previous token without advancing the token stream
    */
    private Token Previous()
    {
        return _tokens[_current - 1];
    }


    // -> error handling methods {r}
    /*
    raises the error to the program itself, and then returns a 
    ParseError to the parser, which is caught in Parse() and 
    results in null being returned
    */
    private ParseError LogParseError(Token token, string message)
    {
        // write the error to the console and set the HadError flag to true,
        // by calling the static Error method in Program.cs
        Program.Error(token, message);

        // the ParseError itself is actually empty, since the error 
        // message is already printed to the console
        return new ParseError();
    }

    /*
    discard tokens until we reach a point where we can continue parsing,
    which is either the end of the file or a token that indicates the start
    of a new statement (i.e. a semicolon or keyword)

    after which, the parser can continue parsing the next statement without
    stopping/breaking; also allowing it to find other errors, not just the first
    */
    private void Synchronize()
    {
        Advance();

        while (!IsAtEnd())
        {
            if (Previous().Type == TokenType.SEMICOLON) return;

            // NOTE: the switch here returns if the current token is 
            // a keyword that indicates the start of a new statement
            switch (Peek().Type)
            {
                case TokenType.FUNC:
                case TokenType.VAR:
                case TokenType.CONST:
                case TokenType.FOR:
                case TokenType.IF:
                case TokenType.WHILE:
                case TokenType.SAY:
                case TokenType.RETURN:
                    return;
            }

            Advance();
        }
    }


}

