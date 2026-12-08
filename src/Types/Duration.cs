using Ileto;

namespace Ileto;

// Class: Duration.cs {gray}
/*
A lightweight record used under-the-hood as the value object for
any token of the Duration type, which is essentially just a ratio
with a specific value range for the denominator.

Also encapsulates its behavior (eg. in operations) within itself 
rather than relying on the Evaluator to enforce those rules -- 
so these methods can be used outside the Evaluator
*/


internal sealed record Duration
{
	public int Numerator { get; }
	public int Denominator { get; }

	private static readonly HashSet<int> _validDenominators = [ 1, 2, 4, 8, 16, 32, 64 ];

	// Duration initialization {o}
	// private constructor; every Duration that exists has passed through factory validation
	private Duration(int numerator, int denominator)
	{
		Numerator = numerator;
		Denominator = denominator;
	}

	// factory method that also validates the input
	public static Duration Create(int numerator, int denominator)
	{
		if (numerator <= 0)
			throw new ArgumentOutOfRangeException(nameof(numerator), "Numerator must be positive.");
		if (_validDenominators.Contains(denominator) == false)
			throw new ArgumentOutOfRangeException(nameof(denominator), "Denominator must be a valid note value (1, 2, 4, 8, 16, 32, or 64).");

		return new Duration(numerator, denominator);
	}


	// Duration arithmetic methods {r}
	public static int SixtyFourthValue(Duration d)
	{
		var quotient = 64 / d.Denominator;
		return d.Numerator * quotient;
	}

	public static (Duration a, Duration b) Similarize(Duration a, Duration b)
	{
		// convert both durations to the lower denominator :D
		(Duration bigD, Duration smallD) = (a.Denominator > b.Denominator) ? (a, b) : (b, a);

		int newDenominator = bigD.Denominator; // keep the smaller denominator for simplicity;
		int newNumerator = smallD.Numerator + (bigD.Numerator * (bigD.Denominator / smallD.Denominator));
		var newSmall = Duration.Create(newNumerator, newDenominator);

		return (bigD, newSmall);
	}

	public Duration Add(Duration other)
	{		
		var similars = Similarize(this, other);
		var newDenom = similars.a.Denominator;
		var newNumer = similars.a.Numerator + similars.b.Numerator;

		return Create(newNumer, newDenom);
	}

	public Duration Subtract(Duration other)
	{
		if (SixtyFourthValue(this) < SixtyFourthValue(other))
		{
			var similars = Similarize(this, other);
			var newDenom = similars.a.Denominator;
			var newNumer = Math.Abs(similars.a.Numerator - similars.b.Numerator);

			return Create(newNumer, newDenom);
		}
		else
		{
			throw new ArgumentException();
		}
	}
	

	public override string ToString()
    {
        return $"{Numerator}~{Denominator}";   // prints the spelling as written
    }
}