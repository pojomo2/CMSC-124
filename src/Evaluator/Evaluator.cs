using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using Ileto.Took;

namespace Ileto;

// Class: Evaluator.cs {gray}
/*
A recursive tree-walking interpreter that actually runs the AST as code,
using the visitor pattern (the evaluator marks itself as a visitor)
*/


class Evaluator : Expr.IVisitor<object> {    
    /*
    The main public API method/entry point for the evaluator
    
    NOTE: the Evaluator is not constructed with its input built-in, with 
    it being passed in; the Evaluator deals in execution state and thus 
    should belong to the global environment; especially important in REPL
    */
    public void Interpret(Expr? expression)
    {
        // since the entirety of the evaluator runs inside here,
        // any RuntimeErrors that surface will be caught here
        // and reported in the Ileto way, not the C# way
        try
        {
            object value = Evaluate(expression);
            Console.WriteLine(Stringify(expression));
        } 
        catch (RuntimeError error)
        {
            Program.RuntimeError(error);
        }
    }

    /*
    Core utility method that evaluates an expr using the
    visitor Accept(); utilized by the yellow methods below
    */
    private object? Evaluate(Expr? expr)
    {
        if (expr is null) return null;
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
        object right = Evaluate(expr.Right);

        // less-mega-switch statement that branches off to each op's
        // method impl; for unary expressions
        switch (expr.Operator.Type)
        {
            case TokenType.BANG:
                return !IsTruthy(right);
             case TokenType.MINUS:
                CheckNumberOperand(expr.Operator, right);
                return -(double)right;
        }

        // null is unreachable if the parser is fully implemented
        return null;
    }

    /*
    Evaluates a binary expression by first evaluating its left and right 
    operands, then applying the operator to the results
    */
    public object? VisitBinaryExpr(Expr.Binary expr)
    {
        object left = Evaluate(expr.Left);
        object right = Evaluate(expr.Right);

        // mega-switch statement that branches off to each op's
        // method impl; for binary expressions
        switch(expr.Operator.Type)
        {
            // (!) comparison operators
            case TokenType.GREATER:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left > (double)right;
            case TokenType.GREATER_EQUAL:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left >= (double)right;
            case TokenType.LESS:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left < (double)right;
            case TokenType.LESS_EQUAL:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left <= (double)right;
            
            // (!) equality operators
            case TokenType.EQUAL_EQUAL:
                return IsEqual(left, right);
            case TokenType.BANG_EQUAL:
                return !IsEqual(left, right);
            
            // (!) arithmetic operators
            case TokenType.MINUS:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left - (double)right;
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
                return (double)left / (double)right;
            case TokenType.STAR:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left * (double)right;
        }

        // null is unreachable if the parser is fully implemented
        return null;
    }


    // -> helper methods handling the low-level evaluating {g}
    private void CheckNumberOperand(Token op, object operand)
    {
        if (operand is double) return;
        throw new RuntimeError(op, "Operand must be a number");
    }

    private void CheckNumberOperands(Token op, object left, object right)
    {
        if (left is double && right is double) return;
        throw new RuntimeError(op, "Operand must be a number");
    }

    private bool IsTruthy(object? value)
    {
        if (value is null) return false;
        if (value is bool booleanValue) return booleanValue;
        return true;
    }

    private bool IsEqual(object a, object b)
    {
        if (a == null && b == null) return true;
        if (a == null) return false;
        return object.Equals(a, b);
    }

    private string Stringify(Object ob)
    {
       if (ob == null) return "nil";

       if (ob is Double) 
        {
            string text = ob.ToString()!;
            if (text.EndsWith(".0"))
            {
                text = text.Substring(0, text.Length - 2);
            }
            return text;
        } 

        return ob.ToString()!;
    }
}                                                                                                                                                                                                           