namespace Ileto;

using static Math;
using IntervalInfo = (int size, char quality, int octave, bool isInverted);

internal static class IntervalUtils
{
	const int NA = 67; // placeholder value for dead values
	
	/* 
	this is the list of the most common/the 'conventional' names
	for each semitone value (+0 semitones to +12 semitones), used
	for functions that need to convert semitones -> intervals
	*/
	public static readonly (int s, char q)[] MainlineIntervals = 
	[
		(1, 'P'), (2, 'm'), (2, 'M'), (3, 'm'), (3, 'M'), 
		(4, 'P'), (5, 'd'), (5, 'P'), (6, 'm'), 
		(6, 'M'), (7, 'm'), (7, 'M'), (8, 'P')
	];

	const string PerfectableProgression = "dPA";
	const string MajorableProgression = "dmMA";

	private static readonly int[] PerfectSemitones = { NA, 0, NA, NA, 5, 7, NA, NA, 12 };
	private static readonly int[] MinorSemitones = { NA, NA, 1, 3, NA, NA, 8, 10, NA }; 
    private static readonly int[] MajorSemitones = { NA, NA, 2, 4, NA, NA, 9, 11, NA };

	public static bool IsSizePerfectable(int n) { return PerfectSemitones[n] != NA; }
	public static bool IsSizeMajorable(int n) { return MajorSemitones[n] != NA; }


	/// <summary>
	/// Return true if the two intervals have the same absolute size,
	/// regardless of spelling.
	/// </summary>
	/// <param name="a"></param>
	/// <param name="b"></param>
	/// <returns></returns>
	public static bool IsEnharmonic(Interval a, Interval b)
	{
		return TotalSemitones(a) == TotalSemitones(b);
	}

	/// <summary>
	/// Get the mainline interval associated with a sub-octave number of semitones.
	/// </summary>
	/// <param name="i"></param>
	/// <returns></returns>
	public static (int s, char q) SemitoneToMainline(int s)
	{
		return MainlineIntervals[s % 12];
	}

	/// <summary>
	/// Return the total semitones of an interval.
	/// </summary>
	/// <param name="info"></param>
	/// <returns></returns>
	public static int TotalSemitones(IntervalInfo info)
	{
		var abs = BasicSemitones(info.quality, info.size) + (12 * info.octave);
		return info.isInverted ? -abs : abs;
	}

	public static int TotalSemitones(Interval i)
	{
		return TotalSemitones((i.Size, i.Quality, i.Octaves, i.IsInverted));
	}
	
	/// <summary>
	/// Return the semitones given just a quality and a sub-octave size.
	/// </summary>
	/// <param name="quality"></param>
	/// <param name="size"></param>
	/// <returns></returns>
	public static int BasicSemitones(char quality, int size)
	{
		return quality switch
		{
			'd' => IsSizeMajorable(size) ? MinorSemitones[size] - 1 : PerfectSemitones[size] - 1,
			'm' => MinorSemitones[size],
			'M' => MajorSemitones[size],
			'P' => PerfectSemitones[size],
			'A' => IsSizeMajorable(size) ? MajorSemitones[size] + 1 : PerfectSemitones[size] + 1,
			_ => NA
		};
	}

	/// <summary>
	/// Decomposes a signed letter-steps value into interval information.
	/// for size, octave and inverted.
	/// </summary>
	/// <param name="steps"></param>
	/// <returns></returns>
	public static IntervalInfo DecomposeLetterSteps(int steps)
	{
		var oct = Abs(steps) / 7;
		var siz = Abs(steps) % 7;
		var inv = steps > 0;
		return new IntervalInfo(siz, '0', oct, inv);
	}

	/// <summary>
	/// Decomposes a signed semitones value into interval information.
	/// </summary>
	/// <param name="semitones"></param>
	/// <returns></returns>
	public static IntervalInfo DecomposeSemitones(int semitones)
	{
		var inv = semitones > 0;
		var octave = Abs(semitones) / 12;
		var remainder = Abs(semitones) % 12;
		var sizedQuality = MainlineIntervals[remainder];
		return new IntervalInfo(sizedQuality.s, sizedQuality.q, octave, inv);
	}


	/// <summary>
	/// Decomposes a signed semitones value, with an accompanying letter-steps
	/// value, into interval information that prioritizes keeping size to match
	/// letter-steps.
	/// </summary>
	/// <param name="letterSteps"></param>
	/// <param name="semitones"></param>
	/// <returns></returns>
	public static IntervalInfo DecomposeLetteredSemitones(int letterSteps, int semitones)
	{
		var octaves = Abs(letterSteps) / 7;
		var size = Abs(letterSteps) % 7;
		var res = new IntervalInfo(size, '0', octaves, false);

		int progIndex;
		int maxIndex;
		string progression;

		if (IsSizePerfectable(size))
		{
			progIndex = 1;
			maxIndex = 2;
			progression = PerfectableProgression;
			res.quality = 'P';
		}
		else
		{
			progIndex = 2;
			maxIndex = 3;
			progression = MajorableProgression;
			res.quality = 'M';
		}

		// continuously adjust quality up or down until the semitones match 
		// the target semitones, the size being the last resort
		while (TotalSemitones(res) > semitones)
		{
			if (progIndex > 0) { progIndex--; } 
			else { size--; progIndex = maxIndex; }
			res.quality = progression[progIndex];
		}
		while (TotalSemitones(res) < semitones)
		{
			if (progIndex < maxIndex) { progIndex++; }
			else { size++; progIndex = 0; }
			res.quality = progression[progIndex];
		}

		return res;
	}
}