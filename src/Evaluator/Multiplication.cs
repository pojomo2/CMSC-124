namespace Ileto;

// Class: Multiplication.cs {gray}
/*
Consolidates all the operations using the token "*" as the operator;
handles every type combination that is relevant and errors if not found
*/


internal static class Multiplication
{
	public static object Apply(Token op, object? left, object? right)
    {
		if ((left is null) || (right is null))
		{
			throw new RuntimeError(op, "Attempt to perform multiplication on null");
		}

        return (left, right) switch
        {
			/* 
			THE OBJECT TYPECASTING IS NECESSARY!!!!
			DO NOT LISTEN TO INTELLISENSE :(
			
			me when i spend an hour trying to figure out why the longs suddenly
			auto-typecast to doubles ugh
			*/
            (long a, long b)     => (object)LongMult(op, a, b),
            (double a, double b) => (object)DoubleMult(op, a, b),
            (long a, double b)   => (object)DoubleMult(op, a, b),
            (double a, long b)   => (object)DoubleMult(op, a, b),
            // (Pitch p, Interval i)    => p.Add(i),
            // (Interval i, Pitch p)    => p.Add(i),
            // (Interval a, Interval b) => a.Add(b),
            // (Duration a, Duration b) => a.Add(b),
            // (Pitch a, Pitch b) => throw new RuntimeError(op, "Cannot add two pitches."),
            _ => throw new RuntimeError(op, "Invalid combination of operands for multiplication.")
        };
    }

	private static long LongMult(Token op, long a, long b)
	{
		Console.WriteLine($"Longmulting {a} and {b}");
		try
		{
			return checked(a * b);
		}
		catch (OverflowException)
		{
			throw new RuntimeError(op, "Integer overflow.");
		}
	}

	private static double DoubleMult(Token op, double a, double b)
	{
		Console.WriteLine($"Dmulting {a} and {b}");
		var prod = a * b;
		
		if (double.IsFinite(prod))
		{
			return prod;
		}
		else
		{
			throw new RuntimeError(op, "Double result out of range.");
		}
	}
}