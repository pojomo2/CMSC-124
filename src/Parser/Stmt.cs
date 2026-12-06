using Ileto;
namespace Ileto.Took;

public abstract class Stmt
{
	public interface IVisitor<R>
	{
		R? VisitExpressionStmt(Expression expr);
		R? VisitPrintStmt(Print expr);
		R? VisitVarStmt(Var expr);
		R? VisitBlockStmt(Block expr);
	}

    public sealed class Expression : Stmt
    {
        public Expr Expr { get; }

		public Expression(Expr expression)
		{
			Expr = expression;
		}
    
        public override R Accept<R>(IVisitor<R> visitor)
        {
            return visitor.VisitExpressionStmt(this);
        }
	}

    public sealed class Print : Stmt
    {
        public Expr Expression { get; }

		public Print(Expr expression)
		{
			Expression = expression;
		}
    
        public override R Accept<R>(IVisitor<R> visitor)
        {
            return visitor.VisitPrintStmt(this);
        }
	}

    public sealed class Var : Stmt
    {
        public Token Name { get; }
        public Expr? Initializer { get; }

		public Var(Token name, Expr? initializer)
		{
			Name = name;
			Initializer = initializer;
		}
    
        public override R Accept<R>(IVisitor<R> visitor)
        {
            return visitor.VisitVarStmt(this);
        }
	}

	public sealed class Block : Stmt
	{
		public List<Stmt> Statements { get; }

		public Block(List<Stmt> statements)
		{
			Statements = statements;
		}

		public override R Accept<R>(IVisitor<R> visitor)
		{
			return visitor.VisitBlockStmt(this);
		}
	}

	public abstract R Accept<R>(IVisitor<R> visitor);
}
