namespace Ileto;

// Class: Negation.cs {gray}
/*
Consolidates all the operations using the token "-" as unary operator;
handles every type combination that is relevant and errors if not found
*/


internal static class Negation
{
	public static object Apply(Token op, object? right)
	{
		return right switch
        {
            long a  	=> (object)(-a),
			double a	=> (object)(-a),
			Interval i	=> i.Invert(),
            _ => throw new RuntimeError(op, "Invalid operand for negation.")
        };
	}
}