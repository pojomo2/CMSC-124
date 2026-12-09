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
			(Pitch a, Pitch b)	 	 => PitchPitch(op, a, b),
            (Pitch p, Interval i)    => PitchInterval(op, p, i),
            (Interval a, Interval b) => IntervalInterval(op, a, b),
			(Interval a, long b)		 => IntervalInt(op, a, b),
			(long a, Interval b)		 => IntervalInt(op, b, a),
            (Duration a, Duration b) => DurationDuration(op, a, b),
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


	private static Pitch PitchInterval(Token op, Pitch p, Interval i)
	{
		try
		{
			var inverted = i.Invert();
			return p.Shift(inverted.LetterSteps, IntervalUtils.TotalSemitones(inverted));
		}
		catch
		{
			throw new RuntimeError(op, "Result out of range.");
		}
	}


	private static Interval IntervalInterval(Token op, Interval a, Interval b)
	{
		try
		{
			var inverted = b.Invert();
			return a.Add(inverted);
		}
		catch
		{
			throw new RuntimeError(op, "Result out of range.");
		}
	}

	private static Interval IntervalInt(Token op, Interval a, long b)
	{
		try
		{
			return a.Widen((int)(-b));
		}
		catch
		{
			throw new RuntimeError(op, "Result out of range.");
		}
	}

	private static Interval PitchPitch(Token op, Pitch a, Pitch b)
	{
		try
		{
			int letterSteps = PitchUtils.LetterStepsFrom(a, b);
			var semitones = a.MidiValue - b.MidiValue;
			var info = IntervalUtils.DecomposeLetteredSemitones(letterSteps, semitones);
			return Interval.Create(info.size, info.quality, info.octave, info.isInverted);
		}
		catch
		{
			throw new RuntimeError(op, "Result out of range.");
		}
	}


	private static Duration DurationDuration(Token op, Duration a, Duration b)
	{
		try
		{
			return a.Subtract(b);
		}
		catch
		{
			throw new RuntimeError(op, "First duration must be greater than the second.");
		}
	}
}