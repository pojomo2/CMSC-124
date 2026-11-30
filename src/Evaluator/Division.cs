namespace Ileto;

// Class: Division.cs {gray}
/*
Consolidates all the operations using the token "/" as the operator;
handles every type combination that is relevant and errors if not found
*/


internal static class Division
{
	public static object Apply(Token op, object? left, object? right)
    {
		if ((left is null) || (right is null))
		{
			throw new RuntimeError(op, "Attempt to perform division on null");
		}

        return (left, right) switch
        {
            (long a, long b)     => (object)LongDivision(op, a, b),
            (double a, double b) => (object)DoubleDivision(op, a, b),
            (long a, double b)   => (object)DoubleDivision(op, a, b),
            (double a, long b)   => (object)DoubleDivision(op, a, b),
            // (Pitch p, Interval i)    => p.Add(i),
            // (Interval i, Pitch p)    => p.Add(i),
            // (Interval a, Interval b) => a.Add(b),
            // (Duration a, Duration b) => a.Add(b),
            // (Pitch a, Pitch b) => throw new RuntimeError(op, "Cannot add two pitches."),
            _ => throw new RuntimeError(op, "Invalid combination of operands for division.")
        };
    }

	private static long LongDivision(Token op, long a, long b)
	{
		// add a manual check for division-by-zero
		if (b == 0) throw new RuntimeError(op, "Cannot divide by zero.");
		
		try
		{
			return checked(a / b);
		}
		catch (OverflowException)
		{
			throw new RuntimeError(op, "Integer overflow.");
		}
	}

	private static double DoubleDivision(Token op, double a, double b)
	{
		var quot = a / b;
		
		if (double.IsFinite(quot))
		{
			return quot;
		}
		else
		{
			throw new RuntimeError(op, "Double result out of range.");
		}
	}
}