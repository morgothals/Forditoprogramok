using System;
using System.Collections.Generic;

namespace Borbas_Peter_ForditoProgBeadando
{
    internal class Rec
    {
        private Token[] input;  
        private int index = 0;   

        public Rec(Token[] tokenek)
        {
            input = tokenek;
        }

        private Token Current
        {
            get
            {
                if (index < input.Length && input[index] != null)
                    return input[index];

                return new Token("EOF", "#");
            }
        }

         string CurrVal => Current.Value;
        string CurrType => Current.Type;

        private void AcceptCode(string expectedCode)
        {
            if (CurrVal == expectedCode)
            {
                index++;
            }
            else
            {
                Console.WriteLine($"Hiba a(z) {index}. pozíción: " +
                    $"Szalagon token: {CurrVal} (típus: {CurrType}); " +
                    $"Várt kód: {expectedCode}");
                throw new Exception("Szintaxis hiba (AcceptCode).");
            }
        }

        private Node ParseIDNode()
        {
           
            if (CurrVal == "TKN_Q")
            {
                AcceptCode("TKN_Q"); 

                if (CurrVal == "TKN_Q")
                {
                    AcceptCode("TKN_Q");
  
                    return new Node("StringLiteralEmpty", "\"\"");
                }

                if (CurrType == "VAR" || CurrType == "CONST")
                {
                    string innerCode = CurrVal;  
                    index++;                      

               
                    if (CurrVal == "TKN_Q")
                    {
                        AcceptCode("TKN_Q");
                        return new Node("StringLiteral", innerCode);
                    }
                    else
                    {
                        Console.WriteLine($"Hiba a{index}. pozon");
                        throw new Exception($"Hiba a{index}. pozon");
                    }
                }

                Console.WriteLine($"Hiba a{index}. pozon");
                throw new Exception($"Hiba a{index}. pozon");
            }

            if (CurrType == "VAR" || CurrType == "CONST")
            {
                string code = CurrVal;   
                index++;
                return new Node("ID", code);
            }

            Console.WriteLine($"Hiba a{index}. pozon");
            throw new Exception($"Hiba a{index}. pozon");
        }

        private bool Is(string code) => CurrVal == code;


        public Node BuildSyntaxTree()
        {
            index = 0;
            Node gyökér = ProgramNode();
            Console.WriteLine("Az elemzés lefutott, a szintaxis helyesnek tűnik. ✔");
            return gyökér;
        }

        public void Program()
        {
            BuildSyntaxTree();
        }

        private Node ProgramNode()
        {
            Node node = new Node("Program");
            Node lista = UtasításListaNode();
            node.Children.Add(lista);
            return node;
        }


        private Node UtasításListaNode()
        {
            Node node = new Node("UtasításLista");

            while (Is("TKN_INT") || Is("TKN_STR") ||
                   Is("TKN_WHILE") || Is("TKN_IF") ||
                   CurrType == "VAR")
            {
                Node utas = UtasításNode();
                node.Children.Add(utas);
            }

            return node;
        }

        private Node UtasításNode()
        {
            if (Is("TKN_INT") || Is("TKN_STR"))
            {
                return DeklarációNode();
            }
            else if (Is("TKN_WHILE"))
            {
                return WhileCiklusNode();
            }
            else if (Is("TKN_IF"))
            {
                return IfElseNode();
            }
            else if (CurrType == "VAR")
            {
                return ÉrtékadásNode();
            }
            else
            {
                throw new Exception("Ismeretlen utasítás");
            }
        }


        private Node DeklarációNode()
        {
            Node node = new Node("Deklaráció");

  
            string tipusKod = CurrVal;
            if (Is("TKN_INT"))
                AcceptCode("TKN_INT");
            else
                AcceptCode("TKN_STR");
            node.Children.Add(new Node("Típus", tipusKod));

 
            Node balId = ParseIDNode();
            Node balCsomó = new Node("BalOldal");
            balCsomó.Children.Add(balId);
            node.Children.Add(balCsomó);

       
            AcceptCode("TKN_ASSIGN");
            node.Children.Add(new Node("Operátor", "TKN_ASSIGN"));

            Node jobbId = ParseIDNode();
            Node jobbCsomó = new Node("JobbOldal");
            jobbCsomó.Children.Add(jobbId);
            node.Children.Add(jobbCsomó);

       
            AcceptCode("TKN_SEMICOLON");
            node.Children.Add(new Node("Pontosvessző", "TKN_SEMICOLON"));

            return node;
        }


        private Node ÉrtékadásNode()
        {
            Node node = new Node("Értékadás");

       
            Node balId = ParseIDNode();
            Node balCsomó = new Node("BalOldal");
            balCsomó.Children.Add(balId);
            node.Children.Add(balCsomó);

            string opKod;
            if (Is("TKN_ASSIGN"))
            {
                opKod = "TKN_ASSIGN";
                AcceptCode("TKN_ASSIGN");
            }
            else if (Is("TKN_PEQ"))
            {
                opKod = "TKN_PEQ";
                AcceptCode("TKN_PEQ");
            }
            else
            {
                Console.WriteLine("Értékadásnál TKN_ASSIGN ( = ) vagy TKN_PEQ ( += ) várt.");
                throw new Exception("Szintaxis hiba (Értékadás).");
            }
            node.Children.Add(new Node("Operátor", opKod));


            Node jobbId = ParseIDNode();
            Node jobbCsomó = new Node("JobbOldal");
            jobbCsomó.Children.Add(jobbId);
            node.Children.Add(jobbCsomó);

       
            AcceptCode("TKN_SEMICOLON");
            node.Children.Add(new Node("Pontosvessző", "TKN_SEMICOLON"));

            return node;
        }

        private Node WhileCiklusNode()
        {
            Node node = new Node("While");

            AcceptCode("TKN_WHILE");
            node.Children.Add(new Node("Kulcsszó", "TKN_WHILE"));

            AcceptCode("TKN_LEFTC");
            node.Children.Add(new Node("NyitóZárójel", "TKN_LEFTC"));

            Node felt = FeltételNode();
            node.Children.Add(felt);

            AcceptCode("TKN_RIGHTC");
            node.Children.Add(new Node("ZáróZárójel", "TKN_RIGHTC"));

            Node blokk = BlokkNode();
            node.Children.Add(blokk);

            return node;
        }

   
        private Node IfElseNode()
        {
            Node node = new Node("IfElse");

            AcceptCode("TKN_IF");
            node.Children.Add(new Node("Kulcsszó", "TKN_IF"));

            AcceptCode("TKN_LEFTC");
            node.Children.Add(new Node("NyitóZárójel", "TKN_LEFTC"));

            Node felt = FeltételNode();
            node.Children.Add(felt);

            AcceptCode("TKN_RIGHTC");
            node.Children.Add(new Node("ZáróZárójel", "TKN_RIGHTC"));


            Node igazBlokk = BlokkNode();
            Node igazNode = new Node("IgazÁg");
            igazNode.Children.Add(igazBlokk);
            node.Children.Add(igazNode);

            AcceptCode("TKN_ELSE");
            node.Children.Add(new Node("Kulcsszó", "TKN_ELSE"));


            Node hamisBlokk = BlokkNode();
            Node hamisNode = new Node("HamisÁg");
            hamisNode.Children.Add(hamisBlokk);
            node.Children.Add(hamisNode);

            return node;
        }


        private Node BlokkNode()
        {
            Node node = new Node("Blokk");

            AcceptCode("TKN_LEFTB");
            node.Children.Add(new Node("NyitóKapcsos", "TKN_LEFTB"));

            Node lista = UtasításListaNode();
            node.Children.Add(lista);

            AcceptCode("TKN_RIGHTB");
            node.Children.Add(new Node("ZáróKapcsos", "TKN_RIGHTB"));

            return node;
        }

        private Node FeltételNode()
        {
            Node node = new Node("Feltétel");

     
            Node balId = ParseIDNode();
            Node balCsomó = new Node("BalOldal");
            balCsomó.Children.Add(balId);
            node.Children.Add(balCsomó);


            string opKod;
            if (Is("TKN_EQ"))
            {
                opKod = "TKN_EQ";
                AcceptCode("TKN_EQ");
            }
            else if (Is("TKN_NEQ"))
            {
                opKod = "TKN_NEQ";
                AcceptCode("TKN_NEQ");
            }
            else
            {
                Console.WriteLine("Feltételben TKN_EQ (==) vagy TKN_NEQ (!=) várt.");
                throw new Exception("Szintaxis hiba (Feltétel).");
            }
            node.Children.Add(new Node("Operátor", opKod));


            Node jobbId = ParseIDNode();
            Node jobbCsomó = new Node("JobbOldal");
            jobbCsomó.Children.Add(jobbId);
            node.Children.Add(jobbCsomó);

            return node;
        }
    }
}
