using Ileto;

namespace Ileto;

// Class: Interval.cs {gray}
/*
A lightweight record used under-the-hood as the value object for
 any token of the Interval type.

Also encapsulates its behavior (eg. in operations) within itself 
rather than relying on the Evaluator to enforce those rules -- 
so these methods can be used outside the Evaluator
*/


internal sealed record Interval
{
    /*
	the problem in parsing intervals is representing the variety of notation musicians usually use:
	
	in some academic circles:
	for a majorable interval like thirds:		for a perfectable interval like fourths:
	d3 = diminished third = 2 semitones			d4 = diminished fourth = 4 semitones
	m3 = minor third = 3 semitones				P4 = perfect fourth = 5 semitones
	M3 = major third = 4 semitones				A4 = augmented fourth = 6 semitones
	A3 = augmented third = 5 semitones
	
	in the Nashville Number System, on the other hand:
	bb3 = diminished third				b4 = diminished fourth
	b3 = minor third					4 = perfect fourth
	3 = major third						#4 = augmented fourth
	#3 = augmented third

	in the classical sphere, people also do it like this sometimes?
	°3 = diminished third				°4 = diminished fourth		
	mi3 = minor third					4 = perfect fourth
	ma3 = major third					+4 = augmented fourth
	+3 = augmented third

	this means that a user writing dim. third and dim. fourth in one convention 
	results in `&d3` and `&d4`, while in another, it is `&bb3` and `&b4` -- 
	not to mention `°` being not present on usual QWERTY keyboards
	
	:D !!

	not to mention, some people also use just the names "second, third, fifth, etc."
	without the quality and it can either mean a major third or minor third depending
	on the current scale :skull:

	so in our current impl, were going to narrow it down (what i think) is the most
	explicit (?) notation, which is just specifying the letters d, m, M and A; were 
	also going to remove the scale-context weirdness so `&4` is a lexical error

	was also thinking of just modifying the Nashville Number System but that could
	be extra unfamiliarity piled on top of the learning curve of Ileto which is
	probably bad language design lmao

	- red
	*/

	public int Size { get; }        // the actual letter gap of the interval (2nd, 3rd, 4th, etc.)
	public int Octaves { get; }		// instead of adding support for 13ths, etc. we can just add an octave property
    public char Quality { get; }    // 'd' diminished, 'm' minor, 'P' perfect, 'M' major, 'A' augmented
	public bool IsInverted { get; } // true means this is a negative interval (going down from the base note)

    private const int MinSize = 1; // represents a unison
    private const int MaxSize = 8; // represents an octave distance
	private const int NA = -67; // marker for readability, that marks invalid size-quality combos

	private static readonly char[] _validPrefixes = ['d', 'm', 'M', 'A', 'P'];
	
	/* 
	this is the list of the most common/the 'conventional' names
	for each semitone value (+1 semitones to +12 semitones), used
	for functions that need to convert semitones -> intervals
	*/
	private static readonly (int s, char q)[] _mainlineIntervals = 
	[
		(2, 'm'), (2, 'M'), (3, 'm'), (3, 'M'), 
		(4, 'P'), (5, 'd'), (5, 'P'), (6, 'm'), 
		(6, 'M'), (7, 'm'), (7, 'M'), (8, 'P')
	];

	private static readonly int[] PerfectSemitones = { NA, 0, NA, NA, 5, 7, NA, NA, 12 };
	private static readonly int[] MinorSemitones = { NA, NA, 1, 3, NA, NA, 8, 10, NA }; 
    private static readonly int[] MajorSemitones = { NA, NA, 2, 4, NA, NA, 9, 11, NA }; 

	public static bool IsSizePerfectable(int n) { return PerfectSemitones[n] != NA; }
	public static bool IsSizeMajorable(int n) { return MajorSemitones[n] != NA; }

	// compute the raw number of semitones; used to compute enharmonic equivalence
	public int SignedSize => IsInverted ? -Size : Size;

	public int LetterSteps => (IsInverted ? -1 : 1) * ((Size - 1) + (7 * Octaves));

	public int TotalSemitones => IsInverted ? -(BasicSemitones + (12 * Octaves)) : (BasicSemitones + (12 * Octaves));
	public int BasicSemitones => Quality switch
	{
		'd' => IsSizeMajorable(Size) ? MinorSemitones[Size] - 1 : PerfectSemitones[Size] - 1,
		'm' => MinorSemitones[Size],
		'M' => MajorSemitones[Size],
		'P' => PerfectSemitones[Size],
		'A' => IsSizeMajorable(Size) ? MajorSemitones[Size] + 1 : PerfectSemitones[Size] + 1,
 		_ => NA
	};

	public bool IsEnharmonicTo(Interval other) => TotalSemitones == other.TotalSemitones;

	// Interval initialization {o}
    // private constructor; every Interval that exists has passed through factory validation
    private Interval(int size, char quality, int octaves, bool isInverted)
    {
        Size = size;
        Quality = quality;
		Octaves = octaves;
		IsInverted = isInverted;
    }

	// this also is in charge of validating the input, since the constructor is private
	public static Interval Create(int size, char quality, int octaves, bool isInverted)
	{
		if (size < MinSize || size > MaxSize)
			throw new ArgumentOutOfRangeException(nameof(size), "Size must be within the valid range.");
		if (_validPrefixes.Contains(quality) == false)
			throw new ArgumentOutOfRangeException(nameof(quality), "Quality must be 'd', 'm', 'P', 'M', 'A'.");
		if (octaves < 0 || octaves > 10)
			throw new ArgumentOutOfRangeException(nameof(octaves), "Octaves must be within the valid range.");
		
		return new Interval(size, quality, octaves, isInverted);
	}


	// Interval arithmetic methods {r}
	/* 
	Widen is one of the definitions of interval addition; it increases the size without 
	changing the quality i.e. minor third widened by 3 = minor 6th; 

	This, of course, forces us to decide how the qualities change going from a 
	perfectable to majorable and vice versa T-T

	- Perfectable -> majorable: dim maps to minor, perfect to major, aug to aug
	- Majorable -> perfectable: dim maps to dim, min/maj to perfect, aug to aug
	*/
	public Interval Widen(int amount)
	{
		var newOctaves = Octaves + (amount / 8);
		var newSize = Size + (amount % 8);
		var newQuality = Quality;

		// adjust the new quality, if there is a mismatch between the new sizes
		if (IsSizeMajorable(newSize) != IsSizeMajorable(newSize)) 
		{
			newQuality = Quality switch
			{
				'A' => 'A',
				'd' => IsSizeMajorable(newSize) ? 'm' : 'd',
				'm' => 'P',
				'M' => 'P',
				'P' => 'M',
				_ => throw new ArgumentOutOfRangeException(nameof(Quality), "Quality must be 'd', 'm', 'P', 'M', 'A'.")
			};
		}

		var output = Interval.Create(newSize, newQuality, newOctaves, IsInverted);
		return output;
	}
	
	/*
	Add is the other definition of interval addition; it increases the 
	raw semitone count and then converts that back into an interval, using
	the mainline intervals mappings
	*/
	public Interval Add(Interval i)
	{
		var sum = TotalSemitones + i.TotalSemitones;
		var negativeSum = sum < 0;
		var abs = Math.Abs(sum);

		if (abs == 0) return Interval.Create(1, 'P', 0, false);   // unison

		var octaves = (abs - 1) / 12;
		var (size, quality) = _mainlineIntervals[(abs - 1) % 12];

		// the scanner writes a perfect octave as unison + 1 octave (&P8); match it
		if (size == 8) { size = 1; octaves += 1; }

		return Interval.Create(size, quality, octaves, negativeSum);
	}

	public Interval Invert()
	{
		var output = Interval.Create(Size, Quality, Octaves, !IsInverted);
		return output;
	}


	public override string ToString()
    {
		string sign = IsInverted ? "-" : "";
		int totalSize = Size + (Octaves * 7);
        return $"&{sign}{Quality}{totalSize}";   // prints the spelling as written
    }
}