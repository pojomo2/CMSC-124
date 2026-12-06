using System.Text;
using Ileto;

namespace Ileto.Took;

internal sealed class AstPrinter : Expr.IVisitor<string>
{
    public string Print(Expr? expr)
    {
        if (expr is null)
        {
            return "nil";
        }

        return expr.Accept(this);
    }

    public string VisitBinaryExpr(Expr.Binary expr)
    {
        return Parenthesize(expr.Operator.Lexeme, expr.Left, expr.Right);
    }

    public string VisitGroupingExpr(Expr.Grouping expr)
    {
        return Parenthesize("group", expr.Expression);
    }

    // Literal formats are part of the --parse contract (tests/lab2 depends on them):
    //   integers print plainly (2), doubles always carry a point (2.0, 2.5),
    //   strings print quoted ("hi"), booleans as true/false, nil as nil,
    //   pitches/intervals as their own source spelling (@C4, &M3).
    public string VisitLiteralExpr(Expr.Literal expr)
    {
        object? v = expr.Value;
        return v switch
        {
            null => "nil",
            bool b => b ? "true" : "false",
            long n => n.ToString(System.Globalization.CultureInfo.InvariantCulture),
            double d => FormatDouble(d),
            StringBuilder or string => "\"" + v.ToString() + "\"",
            _ => v.ToString() ?? "nil"
        };
    }

    private static string FormatDouble(double d)
    {
        string s = d.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
        return s.IndexOfAny(new[] { '.', 'E' }) < 0 ? s + ".0" : s;
    }    

    public string VisitUnaryExpr(Expr.Unary expr)
    {
        return Parenthesize(expr.Operator.Lexeme, expr.Right);
    }


    private string Parenthesize(string name, params Expr[] exprs)
    {
        var builder = new StringBuilder();
        builder.Append('(').Append(name);

        foreach (Expr expr in exprs)
        {
            builder.Append(' ').Append(Print(expr));
        }

        return builder.Append(')').ToString();
    }

    //Implements the AST visitor method for variable-expression nodes
    /*
        Expr.Variable represents code like score.
        expr.Name is the identifier token.
        Lexeme is the original text of that identifier.
        It returns that text so AstPrinter can print the variable name.
    */
    public string VisitVariableExpr(Expr.Variable expr)
    {
        return expr.Name.Lexeme;
    }

    public string VisitAssignExpr(Expr.Assign expr)
    {
        return "(= " + expr.Name.Lexeme + " " + Print(expr.Value) + ")";
    }

    // Statement printing, one line per top-level statement for --parse:
    //   expression statement -> just the expression      (+ 1 2)
    //   say                  -> (say <expr>)
    //   var                  -> (var x) or (var x <expr>)
    //   block                -> (block <stmt> ...)

    public string Print(Stmt stmt)
    {
        switch (stmt)
        {
            case Stmt.Expression e:
                return Print(e.Expr);

            case Stmt.Print p:
                return "(say " + Print(p.Expression) + ")";

            case Stmt.Var v:
                return v.Initializer is null
                    ? "(var " + v.Name.Lexeme + ")"
                    : "(var " + v.Name.Lexeme + " " + Print(v.Initializer) + ")";

            case Stmt.Block b:
                var sb = new StringBuilder("(block");
                foreach (Stmt inner in b.Statements)
                    sb.Append(' ').Append(Print(inner));
                return sb.Append(')').ToString();

            default:
                return "";
        }
    }



}