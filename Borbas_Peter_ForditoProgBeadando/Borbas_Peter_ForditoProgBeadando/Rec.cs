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



		private Token GetCurrentToken()
		{
			if (index < input.Length )
			{
				return input[index];
			}

			return new Token("EOF", "#");
		}

		

		private void AcceptValue(string expectedValue)
		{
			Token current = GetCurrentToken();

			if (current.Value == expectedValue)
			{
				index++;
			}
			else
			{
				Error(expectedValue);
			}
		}



		private void Error(string expected)
		{
			Token current = GetCurrentToken();

			Console.WriteLine(
				$"Hiba a {index}. tokennél. Szalagon token: {current.Type} ({current.Value}) Várt token: {expected}");

		}

		private bool KezdoUtasitas()
		{
			Token current = GetCurrentToken();

		
			return current.Value == "TKN_INT" || current.Value == "TKN_STR" || current.Value == "TKN_WHILE" || current.Value == "TKN_IF" || current.Type == "VAR";
		}



		public Node BuildSyntaxTree()
		{
			index = 0;

			Node root = ParseProgram();

			Token current = GetCurrentToken();
			if (index < input.Length && current.Type != "EOF")
			{
				Error("a program vége");
			}

			Console.WriteLine("Helyes.");
			return root;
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
			Token current = GetCurrentToken();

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

	
			Token current = GetCurrentToken();
			string tipusKod = current.Value; 

			if (tipusKod == "TKN_INT")
			{
				AcceptValue("TKN_INT");


			}
			else if (tipusKod == "TKN_STR")
			{
				AcceptValue("TKN_STR");
			}
			else
			{
				Error("TKN_INT vagy TKN_STR");
			}

			node.Children.Add(new Node("Típus", tipusKod));


			Node balNode = new Node("BalOldal");
			balNode.Children.Add(ParseID());

			node.Children.Add(balNode);


			AcceptValue("TKN_ASSIGN");
			node.Children.Add(new Node("Operátor", "TKN_ASSIGN"));

	
			Node jobbNode = new Node("Jobb");

			jobbNode.Children.Add(ParseStringOrID());
			node.Children.Add(jobbNode);

		
			AcceptValue("TKN_SEMICOLON");
			node.Children.Add(new Node("Semicolon", "TKN_SEMICOLON"));

			return node;
		}

		 Node ParseAssignment()
		{
			Node node = new Node("Értékadás");

		
			Node balCsomó = new Node("Bal");
			balCsomó.Children.Add(ParseID());
			node.Children.Add(balCsomó);

		
			Token current = GetCurrentToken();
			string op;

			if (current.Value == "TKN_ASSIGN")
			{
				op = "TKN_ASSIGN";
				AcceptValue("TKN_ASSIGN");
			}
			else if (current.Value == "TKN_PEQ")
			{
				op = "TKN_PEQ";
				AcceptValue("TKN_PEQ");
			}
			else
			{
			
				op = "Hiba";
			}

			node.Children.Add(new Node("Operátor", op));

		
			Node jobbCsomó = new Node("Jobb");
			jobbCsomó.Children.Add(ParseStringOrID());
			node.Children.Add(jobbCsomó);

		
			AcceptValue("TKN_SEMICOLON");
			node.Children.Add(new Node("Semicolon", "TKN_SEMICOLON"));

			return node;
		}

		 Node ParseWhile()
		{
			Node node = new Node("While");

			AcceptValue("TKN_WHILE");
			node.Children.Add(new Node("Keyword", "TKN_WHILE"));

			AcceptValue("TKN_LEFTC");
			node.Children.Add(new Node("NyitóZ", "TKN_LEFTC"));

			Node felt = ParseCondition();
			node.Children.Add(felt);

			AcceptValue("TKN_RIGHTC");
			node.Children.Add(new Node("ZáróZ", "TKN_RIGHTC"));

			Node blokk = ParseBlock();
			node.Children.Add(blokk);

			return node;
		}






		 Node ParseIfElse()
		{
			Node node = new Node("IfElse");

			AcceptValue("TKN_IF");

			node.Children.Add(new Node("Keyword", "TKN_IF"));

			AcceptValue("TKN_LEFTC");
			node.Children.Add(new Node("NyitóZ", "TKN_LEFTC"));

			Node felt = ParseCondition();

			node.Children.Add(felt);

			AcceptValue("TKN_RIGHTC");
			node.Children.Add(new Node("ZáróZ", "TKN_RIGHTC"));

			Node igazBlokk = new Node("IgazÁg");
			igazBlokk.Children.Add(ParseBlock());
			node.Children.Add(igazBlokk);

			AcceptValue("TKN_ELSE");



			node.Children.Add(new Node("Keyword", "TKN_ELSE"));

			Node hamisBlokk = new Node("HamisÁg");
			hamisBlokk.Children.Add(ParseBlock());

			node.Children.Add(hamisBlokk);

			return node;
		}




		 Node ParseBlock()
		{
			Node node = new Node("Blokk");

			AcceptValue("TKN_LEFTB");
			node.Children.Add(new Node("NyitóK", "TKN_LEFTB"));

			Node lista = ParseStatementList();
			node.Children.Add(lista);

			AcceptValue("TKN_RIGHTB");
			node.Children.Add(new Node("ZáróK", "TKN_RIGHTB"));

			return node;
		}




		 Node ParseCondition()
		{
			Node node = new Node("Feltétel");


			Node leftNode = new Node("Bal");
			leftNode.Children.Add(ParseStringOrID());

			node.Children.Add(leftNode);


			Token current = GetCurrentToken();
			string opKod;

			if (current.Value == "TKN_EQ")
			{
				opKod = "TKN_EQ";
				AcceptValue("TKN_EQ");
			}


			else if (current.Value == "TKN_NEQ")
			{
				opKod = "TKN_NEQ";
				AcceptValue("TKN_NEQ");
			}
			else
			{
				Error("'==' vagy '!=' operátor");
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
			Token current = GetCurrentToken();

			if (current.Value == "TKN_Q")
			{
				return ParseString();
			}

			return ParseID();
		}


		 Node ParseID()
		{
			Token current = GetCurrentToken();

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
	
			AcceptValue("TKN_Q");

			Token current = GetCurrentToken();

	
			if (current.Value == "TKN_Q")
			{
				AcceptValue("TKN_Q");
				return new Node("EmptyString", "\"\"");
			}

		
			if (current.Type == "VAR" || current.Type == "CONST")
			{
				string innerCode = current.Value;
				index++;

				AcceptValue("TKN_Q");

				return new Node("EmptyString", innerCode);
			}



		
			return null!;
		}
	}
}
