using System.Globalization;
using System.Text;
using Ileto;

namespace Ileto;

public class Scanner
{

    private readonly string _source;
    private readonly List<Token> _tokens = new List<Token>();
    private int _start = 0;
    private int _current = 0;
    private int _line = 1;

    // error flag: used to stop scanning when an error is detected
    private bool _hadError = false;


    private static readonly Dictionary<string, TokenType> keywords = new()
    {
        // Special values
        { "Yea",          TokenType.TRUE },
        { "Nay",          TokenType.FALSE },
        { "Nil",          TokenType.NIL },

        // Variables, functions, classes
        { "var",          TokenType.VAR },
        { "const",        TokenType.CONST },
        { "func",         TokenType.FUNC },
        { "requite",      TokenType.RETURN },
        //{ "class",        TokenType.CLASS },

        // Logic and membership
        { "in",           TokenType.IN },
        { "is",           TokenType.IS },
        //{ "inherits",     TokenType.INHERITS },
        { "and",          TokenType.AND},
        { "or",           TokenType.OR},
        { "not",          TokenType.NOT},

        // Control flow and loops
        { "whilst",       TokenType.WHILE },
        { "for",          TokenType.FOR },
        { "amongst",      TokenType.FOREACH },
        { "desist",       TokenType.BREAK },
        { "proceed",      TokenType.CONTINUE },
        { "provided",     TokenType.IF },
        { "yet",          TokenType.YET },        // "yet provided" = else-if, parser combines these
        { "otherwise",    TokenType.ELSE },

        // Event-related
        { "proclamation", TokenType.PROCLAMATION },
        { "proclaim",     TokenType.PROCLAIM },
        { "upon",         TokenType.UPON },
        { "observe",      TokenType.OBSERVE },
        // { "Integer",      TokenType.INTEGER },
        // { "Float",        TokenType.FLOAT },
        // { "Boolean",      TokenType.BOOLEAN },
        // { "Char",         TokenType.CHAR },
        // { "String",       TokenType.STRING_TYPE },

        // Other
        { "say",          TokenType.SAY }
    };


    public Scanner(string source)
    {
        _source = source;
    }

    public List<Token> ScanTokens()
    {
        while (!IsAtEnd())
        {
            // we are at the beginning of the next lexeme
            _start = _current;
            ScanToken();

            if (_hadError)
            {
                _tokens.Add(
                    new Token(
                        TokenType.EOF,
                        "",
                        null,
                        _line
                    )
                );
                return _tokens;
            }
        }

        _tokens.Add(
            new Token(
                TokenType.EOF,
                "",
                null,
                _line
            )
        );
        return _tokens;
    }


    // features the mega-switch case that branches out into all the pattern
    // matching rules
    private void ScanToken()
    {
        char c = Advance();
        switch (c)
        {
            case '(':
                AddToken(TokenType.LEFT_PAREN);
                break;
            case ')':
                AddToken(TokenType.RIGHT_PAREN);
                break;
            case '{':
                AddToken(TokenType.LEFT_BRACE);
                break;
            case '}':
                AddToken(TokenType.RIGHT_BRACE);
                break;
            case ',':
                AddToken(TokenType.COMMA);
                break;
            case '.':
                AddToken(TokenType.DOT);
                break;
            case '-':
                AddToken(Match('=') ? TokenType.MINUS_EQUAL : TokenType.MINUS);
                break;
            case '+':
                AddToken(Match('=') ? TokenType.PLUS_EQUAL : TokenType.PLUS);
                break;
            case ';':
                AddToken(TokenType.SEMICOLON);
                break;
            case '[':
                AddToken(TokenType.LEFT_BRACKET);
                break;
            case ']':
                AddToken(TokenType.RIGHT_BRACKET);
                break;
            case '*':
                AddToken(Match('=') ? TokenType.STAR_EQUAL : TokenType.STAR);
                break;
            case '!':
                AddToken(Match('=') ? TokenType.BANG_EQUAL : TokenType.NOT);
                break;
            case '=':
                AddToken(Match('=') ? TokenType.EQUAL_EQUAL : TokenType.EQUAL);
                break;
            case '<':
                AddToken(Match('=') ? TokenType.LESS_EQUAL : TokenType.LESS);
                break;
            case '>':
                AddToken(Match('=') ? TokenType.GREATER_EQUAL : TokenType.GREATER);
                break;
            case '%':
                AddToken(Match('=') ? TokenType.MODULO_EQUAL : TokenType.MODULO);
                break;
            case '/':
                if (Match('/'))
                {
                    if (Peek() == '=')
                    {
                        Advance();
                        AddToken(TokenType.SLASH_SLASH_EQUAL);
                    }
                    else if (IsDoubleSlashOperator())
                    {
                        AddToken(TokenType.SLASH_SLASH);
                    }
                    else
                    {
                        while (Peek() != '\n' && !IsAtEnd())
                            Advance();
                    }
                }
                else if (Match('#'))
                {
                    BlockComment();
                }
                else if (Match('='))
                {
                    AddToken(TokenType.SLASH_EQUAL);
                }
                else
                {
                    AddToken(TokenType.SLASH);
                }
                break;

            case '&':
                // attempt to match the AND operation
                if (Match('&'))
                {
                    AddToken(TokenType.AND);
                }
                else
                {
                    // attempt to create an interval token, and flag an error if impossible
                    Interval();
                }
                break;

            case '@':
                Pitch();
                break;

            case '|':
                if (Match('|'))
                {
                    AddToken(TokenType.OR);
                }
                else
                {
                    Error("Unexpected character.");
                }
                break;

            case '#':
                // for single line comments, keep Advance-ing until newline or EOF
                while (Peek() != '\n' && !IsAtEnd())
                {
                    Advance();
                }
                break;

            case ' ':
            case '\r':
            case '\t':
                //ignore white space
                break;
            case '\n':
                _line++;
                break;

            case '"': String(); break;
            case '\'': Character(); break;

            default:
                if (IsDigit(c))
                {
                    Number();
                }
                else if (IsAlpha(c))
                {
                    Identifier();
                }
                else
                {
                    Error("Unexpected character.");
                }
                break;
        }
    }

    private void Identifier()
    {
        while (IsAlphaNumeric(Peek())) Advance();

        String text = _source[_start.._current];

        if (text == "annotate")
        {
            while (Peek() != '\n' && !IsAtEnd()) Advance();
            return; //discard, no token added
        }

        TokenType type = keywords.TryGetValue(text, out var keywordType)
            ? keywordType
            : TokenType.IDENTIFIER;

        AddToken(type);
    }

    // {v}
    private void Number()
    {
        // Track whether the literal contains a decimal point
        bool isDouble = false;

        // Consume the integer portion before the decimal point
        while (char.IsDigit(Peek())) 
            Advance();

        // A dot is a decimal separator only when followed by another digit
        if (Peek() == '.' &&
            char.IsDigit(PeekNext()))
        {
            isDouble = true;
            Advance();

            // Consume the fractional digits after the decimal point
            while (char.IsDigit(Peek()))
                Advance();
        }

        // Use the exact source text to preserve the literal's spelling
        string text = _source.Substring(_start, _current - _start);

        if (isDouble)
        {
            // Decimal literals are represented as doubles
            AddToken(
                TokenType.DOUBLE,
                double.Parse(
                    text,
                    CultureInfo.InvariantCulture
                )
            );
        }
        else
        {
            // Whole-number literals are represented as long integers
            if (!long.TryParse(
                text,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out long numerator))
            {
                Error("Integer literal out of range");
                return;
            }

            //A tilde after an integer starts a duration literal, e.g. 1~4
            if (Peek() == '~')
            {
                Advance(); //consume '~'

                if(numerator > int.MaxValue)
                {
                    Error("Invalid duration literal");
                    return;
                }

                Duration((int)numerator);
                return;
            }
            
            AddToken(TokenType.INTEGER, numerator);
        }
    }


    // {r}
    private void Pitch()
    {
        /*
        go into this method upon scanning `@`; pitches are defined
        with the syntax `@ ['A'-'G'] ['#' | 'b` | '' ] ['-1' - '9']`
        */

        char letter;
        int accidental;
        int octave;

        // handle the letter and accidental first
        if (IsAlpha(Peek()))
        {
            letter = Advance();

            // check for accidental
            if (Peek() == '#' || Peek() == 'b')
            {
                accidental = (Advance() == '#') ? 1 : -1;
            }
            else
            {
                accidental = 0;
            }
        }
        else
        {
            Error("Invalid pitch literal.");
            return;
        }

        // next, handle the octave, which must be a single digit (-1 to 9)
        if (Peek() == '-')
        {
            Advance();
        }

        if (IsDigit(Peek()))
        {
            Advance();

            // handle the case where the digit is multiple digits
            if (IsDigit(PeekNext()))
            {
                Error("Invalid pitch literal.");
                return;
            }
        }
        else
        {
            Error("Invalid pitch literal.");
            return;
        }

        string text = _source.Substring(_start, _current - _start);

        // the octave substring starts on the third character if no '#'/'b'; it sits
        // on the fourth character otherwsie
        string octaveSubstr = (accidental == 0) ? text.Substring(2) : text.Substring(3);

        var parseSuccess = int.TryParse(
            octaveSubstr, // attempt to parse the source text 4th character onward (`@C#3`)
            NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture,
            out octave
        );

        if (parseSuccess)
        {
            try
            {
                AddToken(TokenType.PITCH, Ileto.Pitch.Create(letter, accidental, octave));
            }
            catch (ArgumentOutOfRangeException)
            {
                // invalid inputs (errors thrown by the Pitch constructor) are caught here
                Error("Invalid pitch literal.");
            }
        }
        else
        {
            // an integer string thats also unparseable is flagged as well
            Error("Invalid pitch literal.");
        }
    }


    // {o}
    private void Interval()
    {
        /*
        go into this method upon scanning `&`; intervals are defined
        with the syntax `& [d | m | P | M | A] [1-80]` 

        (an 80th interval isnt the *exact* limit, but an approximate one; 
        as long as the final semitone distance < 128 its all good (if not 
        we catch an error thrown by the factory method)

        ex. `&d5` = diminished fifth, `&P8` = perfect octave
        */

        int size;
        int octaves;
        char quality;

        // scan for the first letter character (d, m, P, M or A)
        if (IsAlpha(Peek()))
        {
            quality = Advance();

            // if there is more than one letter, flag an error
            if (IsAlpha(Peek()))
            {
                Error("Invalid interval literal.");
                return;
            }
        }
        else
        {
            Error("Invalid interval literal.");
            return;
        }

        // scan for the raw size, which must be a positive integer (1-75)
        if (!IsDigit(Peek()))
        {
            // if the next character is not a digit, flag an error
            Error("Invalid interval literal.");
            return;
        }

        while (IsDigit(Peek()))
        {
            Advance();
        }

        string text = _source.Substring(_start, _current - _start);
        var parseSuccess = int.TryParse(
                text.Substring(2),
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out int n
            );

        // catch any overflows as lexical errors
        if (parseSuccess == false)
        {
            Error("Invalid interval literal.");
            return;
        }

        // the wonky modulo makes it so that size goes from 1-7
        size = ((n - 1) % 7) + 1;

        // octaves dont get a +1 because 'same octave' is not octave = 1
        octaves = (n - 1) / 7;

        // *try* to create an interval out of this information, but
        // if still invalid, flag an error
        try
        {
            var i = Ileto.Interval.Create(size, quality, octaves, false);
            AddToken(TokenType.INTERVAL, i);
        }
        catch (ArgumentOutOfRangeException)
        {
            Error("Invalid interval literal.");
        }
    }


    // {y}
    private void Duration(int numerator)
    {
        /*
        go into this method upon scanning `~`; the first number scanned is
        passed in; the syntax is `[integer] & [2^0 - 2^6]` 
        */

        // start scanning the denominator number
        List<char> digits = new List<char>();
        while (IsDigit(Peek())) { digits.Add(Advance()); }

        if (digits.Count <= 0 || digits.Count >= 3)
        {
            Error("Invalid duration literal.");
            return;
        }

        // parse the denominator number and attempt to create a Duration object with it
        int denominator = 0;
        var parseSuccess = int.TryParse(
            string.Join("", digits),
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out denominator
        );

        if (parseSuccess == false)
        {
            Error("Invalid duration literal.");
            return;
        }

        try
        {
            var d = Ileto.Duration.Create(numerator, denominator);
            AddToken(TokenType.DURATION, d);
        }
        catch
        {
            Error("Invalid duration literal.");
            return;
        }
    }


    // {g}
    private void String()
    {
        var value = new StringBuilder();

        while (Peek() != '"' && !IsAtEnd())
        {
            if (Peek() == '\\')
            {
                Advance(); // consume '\'
                if (IsAtEnd())
                {
                    Error("Unterminated escape sequence.");
                    return;
                }

                char escape = Advance();

                switch (escape)
                {
                    case 'n': value.Append('\n'); break;
                    case 't': value.Append('\t'); break;
                    case 'r': value.Append('\r'); break;
                    case '"': value.Append('"'); break;
                    case '\\': value.Append('\\'); break;
                    default:
                        Error("Invalid escape sequence.");
                        return;
                }
                continue;
            }

            if (Peek() == '\n') _line++;
            value.Append(Advance());
        }

        if (IsAtEnd())
        {
            Error("Untermianted string.");
            return;
        }

        Advance(); // consume the closing double-quote

        AddToken(TokenType.STRING, value.ToString());

    }

    private void Character()
    {
        while (Peek() != '\'' && !IsAtEnd())
        {
            if (Peek() == '\n') _line++;
            Advance();
        }

        if (IsAtEnd())
        {
            Error("Unterminated character.");
            return;
        }

        Advance(); //the closing '

        string value = _source.Substring(_start + 1, _current - _start - 2);

        if (value.Length != 1)
        {
            Error("Character literal must contain exactly one character.");
            return;
        }

        AddToken(TokenType.CHARACTER, value[0]);
    }

    private void BlockComment()
    {
        while (!(Peek() == '#' && PeekNext() == '/') && !IsAtEnd())
        {
            if (Peek() == '\n') _line++;
            Advance();
        }

        if (IsAtEnd())
        {
            Error("Unterminated block comment.");
            return;
        }

        Advance(); // consume '#'
        Advance(); // consume '/'

        // no AddToken; comments are discarded, not tokenized
    }

    private bool IsDoubleSlashOperator()
    {
        int lineStart = _start;
        while (lineStart > 0 && _source[lineStart - 1] != '\n')
            lineStart--;

        string prefix = _source[lineStart.._start];
        if (string.IsNullOrWhiteSpace(prefix))
            return false;

        int lineEnd = _current;
        while (lineEnd < _source.Length && _source[lineEnd] != '\n')
            lineEnd++;

        string remainder = _source[_current..lineEnd].TrimStart();

        // Inline harness annotations must remain comments.
        if (remainder.StartsWith("expect", StringComparison.OrdinalIgnoreCase))
            return false;

        // An operator expression must continue to a semicolon
        // Genuine operators have operands and continue to a semicolon
        return remainder.Contains(';');
    }


    private bool Match(Char expected)
    {
        if (IsAtEnd()) return false;
        if (_source[_current] != expected) return false;

        _current++;
        return true;
    }

    private Char Peek()
    {
        if (IsAtEnd()) return '\0';
        return _source[_current];
    }

    private Char PeekNext()
    {
        if (_current + 1 >= _source.Length) return '\0';
        return _source[_current + 1];

    }

    private bool IsAlpha(Char c)
    {
        return (c >= 'a' && c <= 'z') ||
               (c >= 'A' && c <= 'Z') ||
               c == '_';
    }

    private bool IsAlphaNumeric(Char c)
    {
        return IsAlpha(c) || IsDigit(c);
    }

    private bool IsDigit(Char c)
    {
        return c >= '0' && c <= '9';
    }



    private Boolean IsAtEnd()
    {
        return _current >= _source.Length;
    }

    private char Advance()
    {
        _current++;
        return _source[_current - 1];
    }

    private void AddToken(TokenType type)
    {
        AddToken(type, null);
    }

    private void AddToken(TokenType type, Object? literal)
    {
        String text = _source.Substring(_start, _current - _start);
        _tokens.Add(new Token(type, text, literal, _line));

    }

    private void Error(string message)
    {
        _hadError = true;
        Program.Error(_line, message);
    }
}


