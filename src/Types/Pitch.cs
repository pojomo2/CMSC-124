using Ileto;

namespace Ileto;

// Class: Pitch.cs {gray}
/*
A lightweight record used under-the-hood as the value object for
 any token of the Pitch type.

Also encapsulates its behavior (eg. in operations) within itself 
rather than relying on the Evaluator to enforce those rules -- 
so these methods can be used outside the Evaluator
*/


using static PitchUtils;

internal sealed record Pitch
{
    public char Letter { get; }       // 'A'..'G'
    public int Accidental { get; }    // -1 flat, 0 natural, +1 sharp
    public int Octave { get; }        // scientific pitch notation: C4 = MIDI 60

    private const int MinMidi = 0;
    private const int MaxMidi = 127;

    // private constructor; every Pitch that exists has passed through factory validation
    private Pitch(char letter, int accidental, int octave)
    {
        Letter = letter;
        Accidental = accidental;
        Octave = octave;
    }

    // MidiValue is derived from spelling and is not the source of truth
    public int MidiValue => NaturalMidi(Letter, Octave) + Accidental;
    

	// factory method that also validates the input
    public static Pitch Create(char letter, int accidental, int octave)
    {
        if (LetterIndex(letter) < 0)
            throw new ArgumentOutOfRangeException(nameof(letter), "Letter must be A-G.");
        if (accidental < -1 || accidental > 1)
            throw new ArgumentOutOfRangeException(nameof(accidental), "Accidental must be -1, 0, or 1.");

        int midi = NaturalMidi(letter, octave) + accidental;
        if (midi < MinMidi || midi > MaxMidi)
            throw new ArgumentOutOfRangeException(nameof(octave), "Pitch is outside MIDI range 0-127.");

        return new Pitch(letter, accidental, octave);
    }

    // when no existing spelling info exists, use sharps
    public static Pitch FromMidi(int midi)
    {
        if (midi < MinMidi || midi > MaxMidi)
            throw new ArgumentOutOfRangeException(nameof(midi), "Pitch is outside MIDI range 0-127.");

        char[] letters = { 'C', 'C', 'D', 'D', 'E', 'F', 'F', 'G', 'G', 'A', 'A', 'B' };
        int[] accidentals = { 0, 1, 0, 1, 0, 0, 1, 0, 1, 0, 1, 0 };
        int pc = midi % 12;
        return Create(letters[pc], accidentals[pc], midi / 12 - 1);
    }


    // pitch arithmetic {i}
    /*
    Unspelled shift: move by raw semitones and re-spell with sharps
    */
    public Pitch Transpose(int semitones) => FromMidi(checked(MidiValue + semitones));

    /* 
	Spelled shift: this is what Pitch + Interval should call, since it
	preserves the spelling paradigm of the original pitch while shifting
    -> letterSteps is how many letter names to move (a third = 2),
    -> semitones is the interval's size (a major third = 4).
	*/
    public Pitch Shift(int letterSteps, int semitones)
    {
		// we prioritize holding true to the letterSteps

		// shiftedPos is the full position of the pitch in terms of
		// letters, NOT in terms of pure semitones!
        int shiftedPos = (Octave * 7) + LetterIndex(Letter) + letterSteps;
        int newOctave = FloorDiv(shiftedPos, 7);

		// if we actually want to get the index of the letter, though
		// we'll have to cut out the octaves
        char newLetter = IndexToLetter(shiftedPos - (newOctave * 7));

        int targetMidi = MidiValue + semitones;
        int accidental = targetMidi - NaturalMidi(newLetter, newOctave);
		
		/*
		iteratively move up or down to different letters, even when
		it breaks the letterSteps, if the accidental <-1 or >1

		this can happen when dealing with dim/aug intervals, and is largely 
		considered idiomatic in music instead of doing double-sharps/flats
		(trust me bro)
		*/
		while (accidental < -1)
		{
			// we cut out two flats and convert it to a note distance
			accidental += 2;
			shiftedPos -= 1;
		}

		while (accidental > 1)
		{
			// the opposite
			accidental -= 2;
			shiftedPos += 1;
		}

		// recalculate the letter & newOctave if anything changed...
		newOctave = FloorDiv(shiftedPos, 7);
		newLetter = IndexToLetter(shiftedPos - newOctave * 7);

        // Create() rejects results w double sharps/flats or leaving 0-127
        return Create(newLetter, accidental, newOctave);
    }


    public override string ToString()
    {
        string acc = Accidental switch { 1 => "#", -1 => "b", _ => "" };
        return $"@{Letter}{acc}{Octave}";   // prints the spelling as written
    }

    private static int FloorDiv(int a, int b) =>
        a / b - ((a % b != 0 && (a < 0) != (b < 0)) ? 1 : 0);
}