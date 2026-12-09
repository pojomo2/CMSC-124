namespace Ileto;

internal static class PitchUtils
{
	/// <summary>
	/// Converts a letter index (index in the C major scale, with 0 mapping
	/// to C) back into the letter.
	/// </summary>
	/// <param name="i"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	public static char IndexToLetter(int i)
    {
        var ordering = "CDEFGAB";
        try
        {
            return ordering[i];
        } 
        catch
        {
            throw new ArgumentException();
        }
    }

    /// <summary>
	/// Obtains the letter's index in the C major scale (ex. C -> 0, G -> 5)
	/// </summary>
	/// <param name="letter"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
    public static int LetterIndex(char letter)
    {
        var ordering = "CDEFGAB";
        try
        {
            return ordering.IndexOf(letter);
        }
        catch
        {
            throw new ArgumentException();
        }
    }

    /// <summary>
	/// Gets the number of semitones of the natural note from the closest C below.
	/// </summary>
	/// <param name="letter"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
    public static int LetterSemitones(char letter)
    {
        int[] intToSemitone = [ 0, 2, 4, 5, 7, 9, 11 ];
        try
        {
            return intToSemitone[LetterIndex(letter)];
        }
        catch
        {
            throw new ArgumentException();
        }
    }

    /// <summary>
	/// Gets the number of letter steps from the origin (midi value 0, C-1).
	/// </summary>
	/// <param name="letter"></param>
	/// <param name="octave"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
    public static int LetterSteps(char letter, int octave)
    {
        try
        {
            return LetterIndex(letter) + (octave * 7);
        }
        catch
        {
            throw new ArgumentException();
        }
    }

    /// <summary>
	/// Gets the letter step difference between two pitches.
	/// </summary>
	/// <param name="letterA"></param>
	/// <param name="octaveA"></param>
	/// <param name="letterB"></param>
	/// <param name="octaveB"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
    public static int LetterStepsFrom(char letterA, int octaveA, char letterB, int octaveB)
    {
        try
        {
            var stepsA = LetterSteps(letterA, octaveA);
            var stepsB = LetterSteps(letterB, octaveB);
            return stepsA - stepsB;
        }
        catch
        {
            throw new ArgumentException();
        }
    }

	/// <summary>
	/// Gets the letter step difference between two pitches.
	/// </summary>
	/// <param name="a"></param>
	/// <param name="b"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	public static int LetterStepsFrom(Pitch a, Pitch b)
    {
        try
        {
            var stepsA = LetterSteps(a.Letter, a.Octave);
            var stepsB = LetterSteps(b.Letter, b.Octave);
            return stepsA - stepsB;
        }
        catch
        {
            throw new ArgumentException();
        }
    }

    /// <summary>
	/// Get the MIDI value of the natural pitch (no accidental) from its letter and octave.
	/// </summary>
	/// <param name="letter"></param>
	/// <param name="octave"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
    public static int NaturalMidi(char letter, int octave)
    {
        try
        {
            return (octave + 1) * 12 + LetterSemitones(letter);
        }
        catch
        {
            throw new ArgumentException();
        }
    }  

    /// <summary>
	/// Check if two pitches are same-sounding, regardless of spelling
	/// </summary>
	/// <param name="a"></param>
	/// <param name="b"></param>
	/// <returns></returns>
    public static bool IsEnharmonic(Pitch a, Pitch b)
    {
        return a.MidiValue == b.MidiValue;
    }
}