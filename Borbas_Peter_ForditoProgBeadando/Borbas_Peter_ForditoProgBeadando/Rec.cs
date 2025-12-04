using System;
using System.Collections.Generic;

namespace Borbas_Peter_ForditoProgBeadando
{
    internal class Rec
    {
        private Token[] input;   // a tokenek tömbje, TKN_ kódokkal
        private int index = 0;   // „fej” pozíció

        public Rec(Token[] tokenek)
        {
            input = tokenek;
        }

        // aktuális token (ha kifutunk a tömbből, akkor "mesterséges" EOF)
        private Token Current
        {
            get
            {
                if (index < input.Length && input[index] != null)
                    return input[index];

                return new Token("EOF", "#");
            }
        }

        // segéd: a következő token Value-ja (pl. "TKN_INT", "TKN_05", "TKN_ASSIGN"...)
        private string CurrVal => Current.Value;

        // segéd: a következő token Type-ja ("WORD", "VAR", "CONST", "EOF"...)
        private string CurrType => Current.Type;


        // ========= accept megfelelője =========

        // accept egy KONKRÉT TKN_ kódot (pl. "TKN_INT", "TKN_ASSIGN", "TKN_LEFTB"...)
        private void AcceptCode(string expectedCode)
        {
            if (CurrVal == expectedCode)
            {
                // Console.WriteLine("Elfogadva: " + expectedCode);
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

        // ========= ID (azonosító / konstans / string) szintaxisfa-csomóponttal =========

        // Egy „ID” lehet:
        // - sima: VAR vagy CONST (pl. TKN_05, TKN_01)
        // - string literál: TKN_Q VAR/CONST TKN_Q  (pl. "success")
        private Node ParseID()
        {
            // 1) STRING LITERÁL: " ... "  -> TKN_Q  VAR/CONST  TKN_Q
            if (CurrVal == "TKN_Q")
            {
                // nyitó idézőjel
                AcceptCode("TKN_Q");

                if (CurrType == "VAR" || CurrType == "CONST")
                {
                    string innerCode = CurrVal;  // pl. TKN_08
                    index++;

                    // záró idézőjel
                    if (CurrVal == "TKN_Q")
                    {
                        AcceptCode("TKN_Q");
                    }
                  
                    else
                    {
                        Console.WriteLine($"Hiba a(z) {index}. pozíción: " +
                            $"Szalagon token: {CurrVal} (típus: {CurrType}); " +
                            $"String literál végén TKN_Q várt.");
                        throw new Exception("Szintaxis hiba (ParseID - string vége).");
                    }

                    return new Node("StringLiteral", innerCode);
                }
                else if (CurrVal == "TKN_Q")
                {
                    AcceptCode("TKN_Q");
                }
                else
                {
                    Console.WriteLine($"Hiba a(z) {index}. pozíción: " +
                        $"Szalagon token: {CurrVal} (típus: {CurrType}); " +
                        $"String literál belsejében VAR vagy CONST várt.");
                    throw new Exception("Szintaxis hiba (ParseID - string belseje).");
                }
            }

            // 2) EGYSZERŰ ID: VAR vagy CONST
            if (CurrType == "VAR" || CurrType == "CONST")
            {
                string code = CurrVal;   // pl. TKN_05 vagy TKN_01
                index++;
                return new Node("ID", code);
            }

            // 3) Egyik sem: hiba
            Console.WriteLine($"Hiba a(z) {index}. pozíción: " +
                $"Szalagon token: {CurrVal} (típus: {CurrType}); " +
                $"Várt: VAR, CONST vagy string literál (TKN_Q ... TKN_Q).");
            throw new Exception("Szintaxis hiba (ParseID).");
        }

     
        // ========= segéd: „mi jön most?” =========

                // Kulcsszó jellegű tokenek TKN_kód alapján
        private bool Is(string code) => CurrVal == code;

        // ID jellegű token RHS-en (feltételekben, értékadás jobb oldalán, stb.)
        private bool IsIDToken() =>
            CurrType == "VAR" || CurrType == "CONST" || CurrVal == "TKN_Q";


        // ========= Nyelvtani szabályok (rekurzív leszállás + faépítés) =========

        // Külső belépési pont: teljes szintaxisfa építése
        public Node BuildSyntaxTree()
        {
            index = 0;
            Node gyökér = ProgramNode();
            Console.WriteLine("Az elemzés lefutott, a szintaxis helyesnek tűnik. ✔");
            return gyökér;
        }

        // A régi Program() kompatibilitás kedvéért (void, csak ellenőriz)
        public void Program()
        {
            BuildSyntaxTree();
        }

        // Program -> UtasításLista
        private Node ProgramNode()
        {
            Node node = new Node("Program");
            Node lista = UtasításListaNode();
            node.Children.Add(lista);
            return node;
        }

        // UtasításLista -> Utasítás UtasításLista | e
        private Node UtasításListaNode()
        {
            Node node = new Node("UtasításLista");

            // amíg egy utasítás eleje jön:
            // int, string, while, if, vagy VAR (azonosító)
            while (Is("TKN_INT") || Is("TKN_STR") ||
                   Is("TKN_WHILE") || Is("TKN_IF") ||
                   CurrType == "VAR")
            {
                Node utas = UtasításNode();
                node.Children.Add(utas);
            }

            return node;
        }

        // Utasítás -> Deklaráció | WhileCiklus | IfElse | Értékadás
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
                Console.WriteLine($"Ismeretlen utasítás kezdete a(z) {index}. pozíciónál: {CurrVal}, {CurrType}");
                throw new Exception("Szintaxis hiba (Utasítás).");
            }
        }

        // Deklaráció -> (TKN_INT | TKN_STR) ID TKN_ASSIGN ID TKN_SEMICOLON
        private Node DeklarációNode()
        {
            Node node = new Node("Deklaráció");

            // Típus
            string tipusKod = CurrVal; // TKN_INT vagy TKN_STR
            if (Is("TKN_INT"))
                AcceptCode("TKN_INT");
            else
                AcceptCode("TKN_STR");
            node.Children.Add(new Node("Típus", tipusKod));

            // Bal oldali azonosító
            Node balId = ParseID();
            Node balCsomó = new Node("BalOldal");
            balCsomó.Children.Add(balId);
            node.Children.Add(balCsomó);

            // =
            AcceptCode("TKN_ASSIGN");
            node.Children.Add(new Node("Operátor", "TKN_ASSIGN"));

            // Jobb oldal
            Node jobbId = ParseID();
            Node jobbCsomó = new Node("JobbOldal");
            jobbCsomó.Children.Add(jobbId);
            node.Children.Add(jobbCsomó);

            // ;
            AcceptCode("TKN_SEMICOLON");
            node.Children.Add(new Node("Pontosvessző", "TKN_SEMICOLON"));

            return node;
        }

        // Értékadás -> ID (TKN_ASSIGN | TKN_PEQ) ID TKN_SEMICOLON
        private Node ÉrtékadásNode()
        {
            Node node = new Node("Értékadás");

            // Bal oldal
            Node balId = ParseID();
            Node balCsomó = new Node("BalOldal");
            balCsomó.Children.Add(balId);
            node.Children.Add(balCsomó);

            // Operátor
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

            // Jobb oldal
            Node jobbId = ParseID();
            Node jobbCsomó = new Node("JobbOldal");
            jobbCsomó.Children.Add(jobbId);
            node.Children.Add(jobbCsomó);

            // ;
            AcceptCode("TKN_SEMICOLON");
            node.Children.Add(new Node("Pontosvessző", "TKN_SEMICOLON"));

            return node;
        }

        // WhileCiklus -> TKN_WHILE TKN_LEFTC Feltétel TKN_RIGHTC Blokk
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

        // IfElse -> TKN_IF TKN_LEFTC Feltétel TKN_RIGHTC Blokk TKN_ELSE Blokk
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

            // igaz ág blokkja
            Node igazBlokk = BlokkNode();
            Node igazNode = new Node("IgazÁg");
            igazNode.Children.Add(igazBlokk);
            node.Children.Add(igazNode);

            AcceptCode("TKN_ELSE");
            node.Children.Add(new Node("Kulcsszó", "TKN_ELSE"));

            // hamis ág blokkja
            Node hamisBlokk = BlokkNode();
            Node hamisNode = new Node("HamisÁg");
            hamisNode.Children.Add(hamisBlokk);
            node.Children.Add(hamisNode);

            return node;
        }

        // Blokk -> TKN_LEFTB UtasításLista TKN_RIGHTB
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

        // Feltétel -> ID (TKN_EQ | TKN_NEQ) ID
        private Node FeltételNode()
        {
            Node node = new Node("Feltétel");

            // Bal oldal
            Node balId = ParseID();
            Node balCsomó = new Node("BalOldal");
            balCsomó.Children.Add(balId);
            node.Children.Add(balCsomó);

            // Operátor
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

            // Jobb oldal
            Node jobbId = ParseID();
            Node jobbCsomó = new Node("JobbOldal");
            jobbCsomó.Children.Add(jobbId);
            node.Children.Add(jobbCsomó);

            return node;
        }
    }
}
