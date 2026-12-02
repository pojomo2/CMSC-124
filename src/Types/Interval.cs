/*

*/

using System.Runtime.CompilerServices;
using Ileto;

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
	
	public int Size { get; }       // the actual letter gap of the interval (2nd, 3rd, 4th, etc.)
    public char Quality { get; }    // 'd' diminished, 'm' minor, 'P' perfect, 'M' major, 'A' augmented

    private const int MinSize = 1; // represents a unison
    private const int MaxSize = 13; // represents a thirteenth (like in Cmaj13)
	private const int NA = -67; // marker for readability, that marks invalid size-quality combos

	private static readonly char[] ValidPrefixes = { 'd', 'm', 'M', 'A', 'P'};

	private static readonly int[] PerfectSemitones = { NA, 0, NA, NA, 5, 7, NA, NA, 12 };
	private static readonly int[] MinorSemitones = { NA, NA, 1, 3, NA, NA, 8, 10, NA }; 
    private static readonly int[] MajorSemitones = { NA, NA, 2, 4, NA, NA, 9, 11, NA }; 

	public bool IsPerfectable => PerfectSemitones[Size] != NA;
	public bool IsMajorable => MajorSemitones[Size] != NA;

	// compute the raw number of semitones; used to compute enharmonic equivalence
	public int Semitones => Quality switch
	{
		'd' => IsMajorable ? MinorSemitones[Size] - 1 : PerfectSemitones[Size] - 1,
		'm' => MinorSemitones[Size],
		'M' => MajorSemitones[Size],
		'P' => PerfectSemitones[Size],
		'A' => IsMajorable ? MajorSemitones[Size] + 1 : PerfectSemitones[Size] + 1,
 		_ => NA
	};


	public bool IsEnharmonicTo(Interval other) => Semitones == other.Semitones;

    // private constructor; every Interval that exists has passed through factory validation
    private Interval(int size, char quality)
    {
        Size = size;
        Quality = quality;
    }

	// factory method that also validates the input
	public static Interval Create(int size, char quality)
	{
		if (size < MinSize || size > MaxSize)
			throw new ArgumentOutOfRangeException(nameof(size), "Size must be within the valid range.");
		if (ValidPrefixes.Contains(quality) == false)
			throw new ArgumentOutOfRangeException(nameof(quality), "Quality must be 'd', 'm', 'P', 'M', 'A'.");

		return new Interval(size, quality);
	}
}