using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Borbas_Peter_ForditoProgBeadando
{
    internal class Lexer
    {
        List<string> SymbolTable = new List<string>();

        Dictionary<string, string> replaces = new Dictionary<string, string>
{
            {"string", "TKN_STR" } ,
            {"int", "TKN_INT" } ,
            {"while", "TKN_WHILE" } ,
            {"if", "TKN_IF" } ,
            {"\"", "TKN_Q" } ,
            {"else", "TKN_ELSE" } ,
            {"==", "TKN_EQ" },
            {"+=", "TKN_PEQ" },
            {"+", "TKN_P" },
            {"!=", "TKN_NEQ" },
            {"=", "TKN_ASSIGN" },
            {";", "TKN_SEMICOLON" },
            {"{", "TKN_LEFTB" },
            {"}", "TKN_RIGHTB" },
            {")", "TKN_RIGHTC" },
            {"(", "TKN_LEFTC" },
        };
        string createSymbolTableIndex(string symbol)
        {
            int actIndex = 0;
            if (!SymbolTable.Contains(symbol))
            {
                SymbolTable.Add(symbol); // Ha új, hozzáadjuk
                actIndex = SymbolTable.Count; // Az indexe
            }
            else
            {
                actIndex = SymbolTable.IndexOf(symbol) + 1; // Ha létezik, lekérjük
            }
            // Formázott index visszaadása (pl. token kód generáláshoz)
            return "TKN_" + "0" + actIndex;
        }




        public Token[] tokenizer(string text, List<Token> tokens)
        {
            string variables = @"([a-z_][a-z0-9_]*)";
            string consts = @"([0-9]+)";
            
          

            text = Regex.Replace(text, consts,
                data =>
                {
                    string tokenCode = createSymbolTableIndex(data.Groups[1].Value);


                    //tokens.Add(new Token("CONST", data.Groups[1].Value));
                    tokens.Add(new Token("CONST", tokenCode));
                    return tokenCode;
                });


            text = Regex.Replace(text, variables,
                data =>
                {
                    string word = data.Groups[1].Value;
                    string original ="";
                    if (data.Index>2)
                    {
                       original = text.Substring(data.Index-3, data.Length+3);

                    }
                    if (original.Contains("TKN"))
                    {
                        return word;
                    }
                    if (word.Contains("string") || word.Contains("int") || word.Contains("while") || word.Contains("if") || word.Contains("else"))
                        return word;

                    if (replaces.ContainsKey(word))
                    {
                        string keyword = replaces[word];     
                        tokens.Add(new Token(keyword, word));   
                        return keyword;                          
                    }
                    else
                    {
                        string tokenCode = createSymbolTableIndex(data.Groups[1].Value);
                        //tokens.Add(new Token("VAR", data.Groups[1].Value));
                        tokens.Add(new Token("VAR", tokenCode));
                        return  tokenCode;
                    }



                });

            text = replaceKeywords(text, tokens);

            string[] darabok = text.Split("TKN_");
            Token[] tokenek = new Token[darabok.Length-1];

            foreach (var item in tokens)
            {
                Console.WriteLine($"{item.Type} : {item.Value}");
            }
            
            for (int i = 0; i < darabok.Length-1; i++)
         
            {
                string token = "TKN_" + darabok[i+1];
                Token ujToken = tokens.Find(x => x.Value == token);
                Console.WriteLine($"{ujToken.Value }");
                tokenek[i] = ujToken;


               
            }

            return tokenek;
        }

        string replaceKeywords(string text, List<Token> tokens)
        {
            foreach (var x in replaces)
            {
                while (text.Contains(x.Key))
                {
                    text = text.Replace(x.Key, x.Value);
                    tokens.Add(new Token("WORD", x.Value));
                }
            }

            text = text.Replace(" ", "");
            return text;
        }

    }
}
