namespace Ileto;

// Class: Addition.cs {gray}
/*
Consolidates all the operations using the token "+" as the operator;
handles every type combination that is relevant and errors if not found
*/


using IUtils = IntervalUtils;

internal static class Addition
{
	public static object Apply(Token op, object? left, object? right)
    {
		if ((left is null) || (right is null))
		{
			throw new RuntimeError(op, "Attempt to perform addition on null");
		}

		if (left is System.Text.StringBuilder leftBuilder)
		{
			left = leftBuilder.ToString();
		}

		if (right is System.Text.StringBuilder rightBuilder)
		{
			right = rightBuilder.ToString();
		}

        return (left, right) switch
        {
            (long a, long b) => LongAddition(op, a, b),
			(double a, double b) => DoubleAddition(op, a, b),
			(long a, double b) => DoubleAddition(op, a, b),
			(double a, long b) => DoubleAddition(op, a, b),
			(string a, string b) => a + b,
			(Pitch p, Interval i) => p.Shift(i.LetterSteps, i.TotalSemitones),
			(Interval i, Pitch p) => p.Shift(i.LetterSteps, i.TotalSemitones),
			(Interval a, Interval b) => a.Add(b),
			(Duration a, Duration b) => a.Add(b),
			(Pitch, Pitch) => throw new RuntimeError(op, "Cannot add two pitches."),
			_ => throw new RuntimeError(op, "Invalid combination of operands for addition.")
        };
    }

	private static long LongAddition(Token op, long a, long b)
	{
		try
		{
			return checked(a + b);
		}
		catch (OverflowException)
		{
			throw new RuntimeError(op, "Integer overflow.");
		}
	}

	private static double DoubleAddition(Token op, double a, double b)
	{
		var sum = a + b;
		
		if (double.IsFinite(sum))
		{
			return sum;
		}
		else
		{
			throw new RuntimeError(op, "Double result out of range.");
		}
	}
}