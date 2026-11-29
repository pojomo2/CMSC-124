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

    public void Interpret(Expr expression)
    {
        try
        {
            Object value = Evaluate(expression);
            Console.WriteLine(Stringify(expression));
        } 
        catch (RuntimeError error)
        {
            Program.RuntimeError(error);
        }
    }

    private object Evaluate(Expr expr)
    {
        return expr.Accept(this);
    }

    // -> visitor methods that implement the eval of each type of AST node {y}
    public object? VisitGroupingExpr(Expr.Grouping expr)
    {
        return Evaluate(expr.Expression);
    }
    
    public object? VisitBinaryExpr(Expr.Binary expr)
    {
        object left = Evaluate(expr.Left);
        object right = Evaluate(expr.Right);

        // mega-switch statement that branches off to each op's
        // method impl; for binary expressions
        switch(expr.Operator.Type)
        {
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
            case TokenType.EQUAL_EQUAL:
                return IsEqual(left, right);
            case TokenType.BANG_EQUAL:
                return !IsEqual(left, right);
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

    public object? VisitLiteralExpr(Expr.Literal expr)
    {
        return expr.Value;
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