using System;
using System.Collections.Generic;

namespace Borbas_Peter_ForditoProgBeadando
{
	internal class Rec
	{
		private readonly Token[] input;
		private int index = 0;



		public Rec(Token[] tokenek)
		{
			input = tokenek;
		}


        public Node SzintexisFaEpites()
        {
            index = 0;

            Node root = ParseProgram();

            Token current = AktualToken();
            if (index < input.Length && current.Type != "EOF")
            {
                Hiba("a program vége");
            }

            Console.WriteLine("Helyes.");
            return root;
        }




        private void Accept(string value)
		{
			Token current = AktualToken();

			if (current.Value == value)
			{
				index++;
			}
			else
			{
				Hiba(value);
			}
		}



		private void Hiba(string expected)
		{
			Token current = AktualToken();

			Console.WriteLine(
				$"Hiba a {index}. tokennél. Szalagon token: {current.Type} ({current.Value}) Várt token: {expected}");

		}

        private Token AktualToken()
        {
            if (index < input.Length)
            {
                return input[index];
            }

            return new Token("EOF", "#");
        }

        private bool KezdoUtasitas()
		{
			Token current = AktualToken();

		
			return current.Value == "TKN_INT" || current.Value == "TKN_STR" || current.Value == "TKN_WHILE" || current.Value == "TKN_IF" || current.Type == "VAR";
		}



	

	

		 Node ParseProgram()
		{
			Node node = new Node("Program");
			Node lista = ParseStatementList();
			node.Children.Add(lista);
			return node;
		}

		Node ParseStatementList()
		{
			Node node = new Node("Utasításlista");

			if (!KezdoUtasitas())
			{
				node.Name = "Epszilon";
				return node;
			}

		
			Node utas = ParseStatement();
			node.Children.Add(utas);

	
			Node maradek = ParseStatementList();
			node.Children.Add(maradek);

			return node;
		}


		 Node ParseStatement()
		{
			Token current = AktualToken();

			if (current.Value == "TKN_INT" || current.Value == "TKN_STR")
			{
				return ParseDeclaration();
			}
			else if (current.Value == "TKN_WHILE")
			{
				return ParseWhile();

			}
			else if (current.Value == "TKN_IF")
			{
				return ParseIfElse();

			}
			else if (current.Type == "VAR")
			{
				return ParseAssignment();
			}

			return null!; 
		}


		 Node ParseDeclaration()
		{
			Node node = new Node("Deklaráció");

	
			Token current = AktualToken();
			string tipusKod = current.Value; 

			if (tipusKod == "TKN_INT")
			{
				Accept("TKN_INT");


			}
			else if (tipusKod == "TKN_STR")
			{
				Accept("TKN_STR");
			}
			else
			{
				Hiba("TKN_INT vagy TKN_STR");
			}

			node.Children.Add(new Node("Típus", tipusKod));


			Node balNode = new Node("BalOldal");
			balNode.Children.Add(ParseID());

			node.Children.Add(balNode);


			Accept("TKN_ASSIGN");
			node.Children.Add(new Node("Operátor", "TKN_ASSIGN"));

	
			Node jobbNode = new Node("Jobb");

			jobbNode.Children.Add(ParseStringOrID());
			node.Children.Add(jobbNode);

		
			Accept("TKN_SEMICOLON");
			node.Children.Add(new Node("Semicolon", "TKN_SEMICOLON"));

			return node;
		}

		 Node ParseAssignment()
		{
			Node node = new Node("Értékadás");

		
			Node balNode = new Node("Bal");
			balNode.Children.Add(ParseID());
			node.Children.Add(balNode);

		
			Token current = AktualToken();
			string op;

			if (current.Value == "TKN_ASSIGN")
			{
				op = "TKN_ASSIGN";
				Accept("TKN_ASSIGN");
			}
			else if (current.Value == "TKN_PEQ")
			{
				op = "TKN_PEQ";
				Accept("TKN_PEQ");
			}
			else
			{
			
				op = "Hiba";
			}

			node.Children.Add(new Node("Operátor", op));

		
			Node jobbCsomó = new Node("Jobb");
			jobbCsomó.Children.Add(ParseStringOrID());
			node.Children.Add(jobbCsomó);

		
			Accept("TKN_SEMICOLON");
			node.Children.Add(new Node("Semicolon", "TKN_SEMICOLON"));

			return node;
		}

		 Node ParseWhile()
		{
			Node node = new Node("While");

			Accept("TKN_WHILE");
			node.Children.Add(new Node("Keyword", "TKN_WHILE"));

			Accept("TKN_LEFTC");
			node.Children.Add(new Node("NyitóZ", "TKN_LEFTC"));

			Node felt = ParseCondition();
			node.Children.Add(felt);

			Accept("TKN_RIGHTC");
			node.Children.Add(new Node("ZáróZ", "TKN_RIGHTC"));

			Node blokk = ParseBlock();
			node.Children.Add(blokk);

			return node;
		}






		 Node ParseIfElse()
		{
			Node node = new Node("IfElse");

			Accept("TKN_IF");

			node.Children.Add(new Node("Keyword", "TKN_IF"));

			Accept("TKN_LEFTC");
			node.Children.Add(new Node("NyitóZ", "TKN_LEFTC"));

			Node felt = ParseCondition();

			node.Children.Add(felt);

			Accept("TKN_RIGHTC");
			node.Children.Add(new Node("ZáróZ", "TKN_RIGHTC"));

			Node igazBlokk = new Node("IgazÁg");
			igazBlokk.Children.Add(ParseBlock());
			node.Children.Add(igazBlokk);

			Accept("TKN_ELSE");



			node.Children.Add(new Node("Keyword", "TKN_ELSE"));

			Node hamisBlokk = new Node("HamisÁg");
			hamisBlokk.Children.Add(ParseBlock());

			node.Children.Add(hamisBlokk);

			return node;
		}




		 Node ParseBlock()
		{
			Node node = new Node("Blokk");

			Accept("TKN_LEFTB");
			node.Children.Add(new Node("NyitóK", "TKN_LEFTB"));

			Node lista = ParseStatementList();
			node.Children.Add(lista);

			Accept("TKN_RIGHTB");
			node.Children.Add(new Node("ZáróK", "TKN_RIGHTB"));

			return node;
		}




		 Node ParseCondition()
		{
			Node node = new Node("Feltétel");


			Node leftNode = new Node("Bal");
			leftNode.Children.Add(ParseStringOrID());

			node.Children.Add(leftNode);


			Token current = AktualToken();
			string opKod;

			if (current.Value == "TKN_EQ")
			{
				opKod = "TKN_EQ";
				Accept("TKN_EQ");
			}


			else if (current.Value == "TKN_NEQ")
			{
				opKod = "TKN_NEQ";
				Accept("TKN_NEQ");
			}
			else
			{
				Hiba("'==' vagy '!=' operátor");
				opKod = "HIBA";
			}


			node.Children.Add(new Node("Operátor", opKod));


		
			Node rightNode = new Node("Jobb");
			rightNode.Children.Add(ParseStringOrID());
			node.Children.Add(rightNode);

			return node;
		}

	
		 Node ParseStringOrID()
		{
			Token current = AktualToken();

			if (current.Value == "TKN_Q")
			{
				return ParseString();
			}

			return ParseID();
		}


		 Node ParseID()
		{
			Token current = AktualToken();

			if (current.Type == "VAR" || current.Type == "CONST")
			{
				string code = current.Value;
				index++;
				return new Node("ID", code);
			}

	
			return null!; 
		}

	
		 Node ParseString()
		{
	
			Accept("TKN_Q");

			Token current = AktualToken();

	
			if (current.Value == "TKN_Q")
			{
				Accept("TKN_Q");
				return new Node("EmptyString", "\"\"");
			}

		
			if (current.Type == "VAR" || current.Type == "CONST")
			{
				string innerCode = current.Value;
				index++;

				Accept("TKN_Q");

				return new Node("EmptyString", innerCode);
			}



		
			return null!;
		}
	}
}
