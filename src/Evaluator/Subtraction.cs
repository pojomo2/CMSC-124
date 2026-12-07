namespace Ileto;

// Class: Subtraction.cs {gray}
/*
Consolidates all the operations using the token "-" as the operator;
handles every type combination that is relevant and errors if not found
*/


internal static class Subtraction
{
	public static object Apply(Token op, object? left, object? right)
    {
		if ((left is null) || (right is null))
		{
			throw new RuntimeError(op, "Attempt to perform subtraction on null");
		}

        return (left, right) switch
        {
            (long a, long b)     => (object)LongSub(op, a, b),
            (double a, double b) => (object)DoubleSub(op, a, b),
            (long a, double b)   => (object)DoubleSub(op, a, b),
            (double a, long b)   => (object)DoubleSub(op, a, b),
			// FIX: pitch - pitch should produce an interval
            (Pitch p, Interval i)    => PitchSub(op, p, i),
            (Interval a, Interval b) => IntervalSub(op, a, b),
            // FIX: duration - duration should succeed if the first ratio is larger
            // (Pitch a, Pitch b) => throw new RuntimeError(op, "Cannot add two pitches."),
            _ => throw new RuntimeError(op, "Invalid combination of operands for subtraction.")
        };
    }

	private static long LongSub(Token op, long a, long b)
	{
		try
		{
			return checked(a - b);
		}
		catch (OverflowException)
		{
			throw new RuntimeError(op, "Integer overflow.");
		}
	}

	private static double DoubleSub(Token op, double a, double b)
	{
		var diff = a - b;
		
		if (double.IsFinite(diff))
		{
			return diff;
		}
		else
		{
			throw new RuntimeError(op, "Double result out of range.");
		}
	}


	private static Pitch PitchSub(Token op, Pitch p, Interval i)
	{
		var inverted = i.Invert();
		return p.Shift(inverted.LetterSteps, inverted.TotalSemitones);
	}


	private static Interval IntervalSub(Token op, Interval a, Interval b)
	{
		var inverted = b.Invert();
		return a.Add(inverted);
	}
}