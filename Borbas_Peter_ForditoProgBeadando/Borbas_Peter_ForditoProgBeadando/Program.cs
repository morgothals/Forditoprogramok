namespace Borbas_Peter_ForditoProgBeadando
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SourceHandler sourceHandler = new SourceHandler();
            sourceHandler.openFile();
            sourceHandler.replaceText();
        
            sourceHandler.clearText();
            Console.WriteLine(sourceHandler.sourceText);

            List<Token> tokens = new List<Token>();

            Lexer lexer = new Lexer();
            var tokenek = lexer.tokenizer(sourceHandler.sourceText, tokens);
           

            for (int i = 0; i < tokenek.Length; i++)
            {
                Console.WriteLine($"{tokenek[i].Type} : {tokenek[i].Value}");

            }


            Rec parser = new Rec(tokenek);
            Node root = parser.SzintexisFaEpites();
           

            Console.WriteLine();
            Console.WriteLine("Szintaxisfa:");
            KiírFa(root);

        }

        static void KiírFa(Node node)
        {
			//if(node.Name != "Utasításlista")
            Console.WriteLine( $"{ node.Name} [{node.Value}]");
            
            foreach (var child in node.Children)
            {
				
				KiírFa(child);
				

			}
        }

    }
}
