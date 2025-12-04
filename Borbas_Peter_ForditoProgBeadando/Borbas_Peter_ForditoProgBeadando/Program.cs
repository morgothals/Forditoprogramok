namespace Borbas_Peter_ForditoProgBeadando
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SourceHandler sourceHandler = new SourceHandler();
            sourceHandler.openFile();
            sourceHandler.replaceText();
            //  Console.WriteLine(sourceHandler.sourceText);


            //   RegexMain regComment = new RegexMain("comment");
            // regComment.input = "// Szia +23";
            //  Console.WriteLine(regComment.mainLoop());

            sourceHandler.clearText();
            Console.WriteLine(sourceHandler.sourceText);

            List<Token> tokens = new List<Token>();

            Lexer lexer = new Lexer();
            var tokenek = lexer.tokenizer(sourceHandler.sourceText, tokens);
            // Console.WriteLine(text);

            for (int i = 0; i < tokenek.Length; i++)
            {
                Console.WriteLine($"{tokenek[i].Type} : {tokenek[i].Value}");

            }


            Rec parser = new Rec(tokenek);
            Node faGyökér = parser.BuildSyntaxTree();
            parser.Program();

            Console.WriteLine("\nSzintaxisfa:");
            KiírFa(faGyökér);

        }

        static void KiírFa(Node node, string indent = "")
        {
            string valuePart = string.IsNullOrEmpty(node.Value) ? "" : $" [{node.Value}]";
            Console.WriteLine(indent + node.Name + valuePart);

            foreach (var gyerek in node.Children)
            {
                KiírFa(gyerek, indent + "  ");
            }
        }

    }
}
