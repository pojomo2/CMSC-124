
namespace Ileto;

public class Token
{
    public TokenType Type { get; }
    public string Lexeme { get; }
    public object? Literal { get; }
    public int Line { get; }


    public Token(TokenType type, string lexeme, object? literal, int line)
    {
        Type = type;
        Lexeme = lexeme;
        Literal = literal;
        Line = line;
    }

    // override the built-in ToString() method to provide a custom 
    // string representation of the Token object (used in the TokenPrinter)
    public override string ToString()
    {
        return Type + " " + Lexeme + " " + Literal;
    }
}