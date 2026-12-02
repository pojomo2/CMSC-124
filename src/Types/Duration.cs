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

	private static readonly HashSet<int> _validDenominators = new() { 1, 2, 4, 8, 16, 32, 64 };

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
	public Duration Add(Duration other)
	{		
		// convert both durations to the lower denominator :)
		(Duration bigD, Duration smallD) = (Denominator > other.Denominator) ? (this, other) : (other, this);

		int newDenominator = smallD.Denominator; // keep the smaller denominator for simplicity;
		int newNumerator = smallD.Numerator + (bigD.Numerator * (bigD.Denominator / smallD.Denominator));

		return Create(newNumerator, newDenominator);
	}


	public override string ToString()
    {
        return $"{Numerator}~{Denominator}";   // prints the spelling as written
    }
}