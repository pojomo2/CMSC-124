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
		
        return (left, right) switch
        {
            (long a, long b) => LongAddition(op, a, b),
			(double a, double b) => DoubleAddition(op, a, b),
			(long a, double b) => DoubleAddition(op, a, b),
			(double a, long b) => DoubleAddition(op, a, b),
			(string a, string b) => a + b,
			(Pitch p, Interval i) => PitchInterval(op, p, i),
			(Interval i, Pitch p) => PitchInterval(op, p, i),
			(Interval a, Interval b) => IntervalInterval(op, a, b),
			(Interval a, long b)		 => IntervalInt(op, a, b),
			(long a, Interval b)		 => IntervalInt(op, b, a),
			(Duration a, Duration b) => DurationDuration(op, a, b),
			(Pitch, Pitch) => throw new RuntimeError(op, "Cannot add two pitches."),
			_ => throw new RuntimeError(op, "Invalid combination of operands for addition.")
        };
    }

	private static long LongAddition(Token op, long a, long b)
	{
		try { return checked(a + b); }
		catch (OverflowException) { throw new RuntimeError(op, "Integer overflow."); }
	}

	private static double DoubleAddition(Token op, double a, double b)
	{
		var sum = a + b;
		
		if (double.IsFinite(sum)) return sum;
		else throw new RuntimeError(op, "Double result out of range.");
	}

	private static Pitch PitchInterval(Token op, Pitch p, Interval i)
	{
		try	{ return p.Shift(i.LetterSteps, i.TotalSemitones); }
		catch { throw new RuntimeError(op, "Pitch result out of range."); }
	}

	private static Interval IntervalInterval(Token op, Interval a, Interval b)
	{
		try	{ return a.Add(b); }
		catch { throw new RuntimeError(op, "Interval result out of range."); }
	}

	private static Interval IntervalInt(Token op, Interval a, long b)
	{
		try	{ return a.Widen((int)b); }
		catch { throw new RuntimeError(op, "Interval result out of range."); }
	}

	private static Duration DurationDuration(Token op, Duration a, Duration b)
	{
		try { return a.Add(b); }
		catch { throw new RuntimeError(op, "Duration result out of range."); }
	}
}