using System.Globalization;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using Ileto.Took;

namespace Ileto;

//FORMALLY known as Interpreter.cs
// Class: Evaluator.cs {gray}
/*
A recursive tree-walking interpreter that actually runs the AST as code,
using the visitor pattern (the evaluator marks itself as a visitor)
*/



class Evaluator : 
    Expr.IVisitor<object?>,
    Stmt.IVisitor<object?> {    
    /*
    The main public API method/entry point for the evaluator
    
    NOTE: the Evaluator is not constructed with its input built-in, with 
    it being passed in; the Evaluator deals in execution state and thus 
    should belong to the global environment; especially important in REPL
    */

        private readonly Environment environment = new();
        public void Interpret(Expr expression)
    {
        try
        {
            object? value = Evaluate(expression);
            Console.WriteLine(Stringify(value));
        }
        catch (RuntimeError error)
        {
            Program.RuntimeError(error);
        }
    }

    //The interpreter accepts a list of statements and evaluates them
    public void Interpret(List<Stmt> statements)
    {
        // since the entirety of the evaluator runs inside here,
        // any RuntimeErrors that surface will be caught here
        // and reported in the Ileto way, not the C# way
        try
        {
            foreach (Stmt statement in statements)
                Execute(statement);
        } 
        catch (RuntimeError error)
        {
            Program.RuntimeError(error);
        }
    }



    //Executes one statement by dispatching it to the matching visitor method
    private void Execute(Stmt stmt)
    {
        stmt.Accept<object?>(this);
    }

    private void ExecuteBlock(List<Stmt> statements,
                              Environment blockEnvironment)
    {
        Environment previous = environment;

        try
        {
            environment = blockEnvironment;

            foreach (Stmt statement in statements)
            {
                Execute(statement);
            }
        } finally
        {
            environment = previous;
        }
    }


    public object? VisitBlockStmt(Stmt.Block stmt)
    {
        ExecuteBlock(stmt.statements, new Environment(environment));
        return null;
    }

    // Evaluates an expression statement but discards its return value
    public object? VisitExpressionStmt(Stmt.Expression stmt)
    {
        Evaluate(stmt.Expr);
        return null;
    }

    //Evaluates a print statement, then writes its formatted value to the console
    public object? VisitPrintStmt(Stmt.Print stmt)
    {
        object? value = Evaluate(stmt.Expr);
        Console.WriteLine(Stringify(value));
        return null;
    }

    public object? VisitVarStmt(Stmt.Var stmt)
    {
        object? value = null;
        if (stmt.Initializer != null)
        {
            value = Evaluate(stmt.Initializer);
        } 

        environment.Define(stmt.Name.Lexeme, value);
        return null;
    }

    /*
    Core utility method that evaluates an expr using the
    visitor Accept(); utilized by the yellow methods below
    */
    private object? Evaluate(Expr expr)
    {
        return expr.Accept(this);
    }

    // -> visitor methods that implement the eval of each type of AST node {y}    
    /*
    Literally just converts a literal leaf node back to the
    value represented, which was stored back in the Scanner
    */
    public object? VisitLiteralExpr(Expr.Literal expr)
    {
        return expr.Value;
    }

    /*
    Evaluates a grouping expression by evaluating its enclosed expression,
    relying on visitor recursion to eventually obtain the final value
    */
    public object? VisitGroupingExpr(Expr.Grouping expr)
    {
        return Evaluate(expr.Expression);
    }

    /*
    Evaluates a unary expression by first evaluating its right-hand side,
    then applying the operator to the result
    */
    public object? VisitUnaryExpr(Expr.Unary expr)
    {
        object? right = Evaluate(expr.Right);

        // less-mega-switch statement that branches off to each op's
        // method impl; for unary expressions
        switch (expr.Operator.Type)
        {
            case TokenType.BANG:
                return !IsTruthy(right);
             case TokenType.MINUS:
                CheckNumberOperand(expr.Operator, right);
                return -(double)right!;
        }

        // null is unreachable if the parser is fully implemented
        return null;
    }

    public object VisitVariableExpr(Expr.Variable expr)
    {
        return environment.Get(expr.Name);
    }

    /*
    Evaluates a binary expression by first evaluating its left and right 
    operands, then applying the operator to the results
    */
    public object? VisitBinaryExpr(Expr.Binary expr)
    {
        object? left = Evaluate(expr.Left);
        object? right = Evaluate(expr.Right);

        // mega-switch statement that branches off to each op's
        // method impl; for binary expressions
        switch(expr.Operator.Type)
        {
            // (!) comparison operators
            case TokenType.GREATER:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! > (double)right!;
            case TokenType.GREATER_EQUAL:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! >= (double)right!;
            case TokenType.LESS:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! < (double)right!;
            case TokenType.LESS_EQUAL:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! <= (double)right!;
            
            // (!) equality operators
            case TokenType.EQUAL_EQUAL:
                return IsEqual(left, right);
            case TokenType.BANG_EQUAL:
                return !IsEqual(left, right);
            
            // (!) arithmetic operators
            case TokenType.MINUS:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! - (double)right!;
            case TokenType.PLUS:
                if (left is double && right is double)
                {
                    return (double)left + (double)right;
                }
                if (left is string && right is string)
                {
                    return (string)left + (string)right;
                }
                throw new RuntimeError(expr.Operator, "Operands must be two numbers or two strings.");
            case TokenType.SLASH:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! / (double)right!;
            case TokenType.STAR:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! * (double)right!;
        }

        // null is unreachable if the parser is fully implemented
        return null;
    }

    // Handles a variable-reference expression, such as `x`.
    // Looks up the variable's current value in the environment.
    public object? VisitVariableExpr(Expr.Variable expr)
    {
        throw new NotImplementedException(
            $"Variable lookup for '{expr.Name.Lexeme}' is not implemented.");
    }

    // Handles a variable declaration statement, such as `var x = 1;`.
    // Evaluates the initializer if present, then defines the variable in the environment.
    public object? VisitVarStmt(Stmt.Var stmt)
    {
        throw new NotImplementedException(
            $"Variable declaration for '{stmt.Name.Lexeme}' is not implemented.");
    }

    //Visitor interface for expression assignments
    public object? VisitAssignExpr(Expression.Assign expr)
    {
        object? value = Evaluate(expr.value);
        environment.Assign(expr.name, value);
        return value;
    }


    // -> helper methods handling the low-level evaluating {g}
    private void CheckNumberOperand(Token op, object? operand)
    {
        if (operand is double) return;
        throw new RuntimeError(op, "Operand must be a number.");
    }

    private void CheckNumberOperands(Token op, object? left, object? right)
    {
        if (left is double && right is double) return;
        throw new RuntimeError(op, "Operands must be numbers.");
    }

    private bool IsTruthy(object? value)
    {
        if (value is null) return false;
        if (value is bool booleanValue) return booleanValue;
        return true;
    }

    private bool IsEqual(object? a, object? b)
    {
        if (a == null && b == null) return true;
        if (a == null) return false;
        return object.Equals(a, b);
    }

    private string Stringify(object? ob)
    {
        return ob switch
        {
            null => "nil",
            bool b => b ? "true" : "false",
            double d => d.ToString(CultureInfo.InvariantCulture),
            _ => ob.ToString()!
        };
    }
}                                                                                                                                                                                                           