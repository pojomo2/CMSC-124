namespace Ileto;

using System.Text;

// Class: Comparison.cs {gray}
/*
Consolidates all the comparison-related operations like ==, != and <;
handles every type combination that is relevant and errors if not found
*/


using static Relation;

public enum Relation
{
	GREATER,
	LESS,
	EQUAL,
	STRICT_EQUAL,
	NOT_EQUAL
}

internal static class Comparison
{	
	
	// Apply switchboard {y}
	public static Relation Compare(Token op, object? left, object? right)
	{
		if ((left is null) || (right is null))
		{
			throw new RuntimeError(op, "Attempt to compare null values.");
		}

		return (left, right) switch
        {
            (long a, long b) 	 => LongLong(op, a, b),
			(double a, double b) => DoubleDouble(op, a, b),
			(long a, double b) 	 => LongDouble(op, a, b),
			(double a, long b) 	 => LongDouble(op, a, b),
			(Pitch a, Pitch b) 		 => PitchPitch(op, a, b),
			(Interval a, Interval b) => IntervalInterval(op, a, b),
			(Duration a, Duration b) => DurationDuration(op, a, b),
			_ => throw new RuntimeError(op, "Invalid combination of operands.")
        };
	}

	public static Relation Equate(Token op, object? left, object? right)
	{
		return (left, right) switch
        {
			(null, null)	 	 => STRICT_EQUAL,
			(null, object b) 	 => NOT_EQUAL,
			(object a, null) 	 => NOT_EQUAL,
            (long a, long b) 	 => LongLong(op, a, b),
			(double a, double b) => DoubleDouble(op, a, b),
			(long a, double b) 	 => LongDouble(op, a, b),
			(double a, long b) 	 => LongDouble(op, a, b),
			(bool a, bool b)	 => BoolBool(op, a, b),
			(string a, string b)	 => StringString(op, a, b),
			(Pitch a, Pitch b) 		 => PitchPitch(op, a, b),
			(Interval a, Interval b) => IntervalInterval(op, a, b),
			(Duration a, Duration b) => DurationDuration(op, a, b),
			_ => NOT_EQUAL
        };
	}


	private static Relation LongLong(Token op, long a, long b)
	{
		if (a == b) return STRICT_EQUAL;
		if (a > b) return GREATER;
		else return LESS;
	}

	private static Relation LongDouble(Token op, double a, double b)
	{
		if (a == b) return EQUAL;
		if (a > b) return GREATER;
		else return LESS;
	}

	private static Relation DoubleDouble(Token op, double a, double b)
	{
		if (a == b) return STRICT_EQUAL;
		if (a > b) return GREATER;
		else return LESS;
	}

	private static Relation BoolBool(Token op, bool a, bool b)
	{
		if (a == b) return STRICT_EQUAL;
		else return NOT_EQUAL;
	}

	private static Relation StringString(Token op, string a, string b)
	{
		if ((object)a == (object)b) return STRICT_EQUAL;
		else if (a == b) return EQUAL;
		else return NOT_EQUAL;
	}



	private static Relation PitchPitch(Token op, Pitch a, Pitch b)
	{
		if (a == b) return STRICT_EQUAL;
		else if (PitchUtils.IsEnharmonic(a, b)) return EQUAL;
		else if (a.MidiValue > b.MidiValue) return GREATER;
		else return LESS;
	}

	private static Relation IntervalInterval(Token op, Interval a, Interval b)
	{
		if (a == b) return STRICT_EQUAL;
		else if (IntervalUtils.IsEnharmonic(a, b)) return EQUAL;
		else if (a.TotalSemitones > b.TotalSemitones) return GREATER;
		else return LESS;
	}

	private static Relation DurationDuration(Token op, Duration a, Duration b)
	{
		if (a == b) return STRICT_EQUAL;
		else if (Duration.Value64(a) == Duration.Value64(b)) return EQUAL;
		else if (Duration.Value64(a) > Duration.Value64(b)) return GREATER;
		else return LESS;
	}
}