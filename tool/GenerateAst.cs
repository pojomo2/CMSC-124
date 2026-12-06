namespace Tools;


// Class: GenerateAst.cs {gray}
/*
Utility responsible for generating the AST CLASSES (not objects)

Uses metaprogramming: takes a list of types and generates C# code 
for each, including properties, constructors, and visitor methods.

The generated classes are written to a specified output directory, 
and the namespace is set to Ileto.
*/


public static class GenerateAst
{
    public static void Main(string[] args){
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: generate_ast <output directory>");
            Environment.Exit(64);
            return;
        }

        var types = new List<string>
        {
            "Assign   : Token name, Expr value",
            "Binary   : Expr left, Token operator, Expr right",
            "Grouping : Expr expression",
            "Literal  : Object value",
            "Unary    : Token operator, Expr right", 
            "Variable : Token name"
        };

        string outputDir = args[0];

        var stmtTypes = new List<string>
        {
            "Block      : List<Stmt> statements",
            "Expression : Expr expression",
            "Print      : Expr expression",
            "Var        : Token name, Expr initializer"
        };

        DefineAst(outputDir, "Stmt", stmtTypes);
        DefineAst(outputDir, "Expr", types);
    }

    // method: DefineAst() {y}
    /* 
    Generates the AST classes based on the provided types 
    and writes them to the specified output directory as
    C# script files.
    */
    private static void DefineAst(string outputDir, string baseName, List<string> types) 
    {
        // create the output directory if it doesn't exist
        Directory.CreateDirectory(outputDir);

        // navigate to the directory and create a new file for the AST classes
        string path = Path.Combine(outputDir, baseName + ".cs");
        using StreamWriter writer = new StreamWriter(path, false, System.Text.Encoding.UTF8);

        // --> below is the part where we write the actual content of the script *o* {y, 0}
        
        // starting with the imports and namespace; we keep this namespace the same 
        // as the one AstPrinter uses
        writer.WriteLine("using Ileto;");
        writer.WriteLine("namespace Ileto.Took;");
        writer.WriteLine();
        writer.WriteLine($"public abstract class {baseName}");
        writer.WriteLine("{");

        // define the visitor interface
        DefineVisitor(writer, baseName, types);

        // we use DefineType to actually write out the body of the class 
        // for each type in the list, including fields, constructor, and visitor method
        foreach (string type in types)
        {
            string[] parts = type.Split(':', 2);
            string className = parts[0].Trim();
            string fields = parts[1].Trim();

            DefineType(writer, baseName, className, fields);
        }

        // close the class and file
        writer.WriteLine();
        writer.WriteLine("\tpublic abstract R Accept<R>(IVisitor<R> visitor);");
        writer.WriteLine("}");
    }


    // method: DefineVisitor() {b}
    /* 
    Writes the visitor interface into the output file, which defines a method for each 
    AST class. The visitor interface is used to implement the visitor pattern, allowing 
    for operations to be performed on nodes w/o modifying individual classes.
    */
    private static void DefineVisitor(StreamWriter writer, string baseName, List<string> types)
    {
        writer.WriteLine("\tpublic interface IVisitor<R>");
        writer.WriteLine("\t{");

        foreach (string type in types)
        {
            string typeName = type.Split(':', 2)[0].Trim();

            writer.WriteLine(
                $"\t\tR? Visit{typeName}{baseName}({typeName} expr);");
        }

        writer.WriteLine("\t}");
    }


    // method: DefineType() {g}
    /* 
    Generates the constructor, properties, and visitor method for each AST class
    based on the provided fields and writes them to the specified output directory.
    */
    private static void DefineType(StreamWriter writer, string baseName, string className, string fieldList)
    {
        string[] fields = fieldList.Split(
            ',',
            StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries
        );

        // write the class declaration for the AST node, which inherits from the base class
        writer.WriteLine($$"""

            public sealed class {{className}} : {{baseName}}
            {
        """);

        // {g,0} 1. generate read-only properties for the node's fields
        foreach (string field in fields)
        {
            string[] parts = field.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            );
            
            string fieldType = parts[0] == "Object" ? "Object" : parts[0];
            string fieldName = parts[1];
            string propertyName = char.ToUpperInvariant(fieldName[0]) + fieldName[1..];
            
            // write the property declaration for the field (ex. public Expr Left { get; })
            writer.WriteLine($$"""
                    public {{fieldType}} {{propertyName}} { get; }
            """); 
        }

        // {g,0} 2. generate the constructor parameters for the AST node
        string[] parameters = new string[fields.Length];

        for (int i = 0; i < fields.Length; i++)
        {
            string[] parts = fields[i].Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);
            
            string fieldType = parts[0] == "Object" ? "object" : parts[0];
            string fieldName = parts[1];
            string parameterName = fieldName == "operator" ? "@operator" : fieldName;
            
            parameters[i] = $"{fieldType} {parameterName}";
        }

        // {g,0} write the constructor body, and assign the constructor params to the properties from (1)
        writer.WriteLine();
        writer.WriteLine($"\t\tpublic {className}({string.Join(", ", parameters)})");
        writer.WriteLine("\t\t{");

        // assign constructor parameters to properties.
        foreach (string field in fields)
        {
            string[] parts = field.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            );

            string fieldName = parts[1];
            string propertyName = char.ToUpperInvariant(fieldName[0]) + fieldName[1..];
            string parameterName = fieldName == "operator" ? "@operator" : fieldName;

            writer.WriteLine($"\t\t\t{propertyName} = {parameterName};");
        }

        writer.WriteLine("\t\t}");

        // {g, 0} 4. generate the visitor dispatch method for the AST node, which calls the appropriate visitor method based on the node's type
        // generate the visitor dispatch method.
        writer.WriteLine($$"""
            
                public override R Accept<R>(IVisitor<R> visitor)
                {
                    return visitor.Visit{{className}}{{baseName}}(this);
                }
        """);

        writer.WriteLine("\t}");
        }
}