using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borbas_Peter_ForditoProgBeadando
{
    internal class RegexMain
    {
        string state = "";
        string finalState = "";
        string errorState = "";
        public string input = ""; 
        int i = 0;

 

        Dictionary<string, string> mainDict = new Dictionary<string, string>();

        Dictionary<string, string> variables = new Dictionary<string, string>()
    {
        {"type", "variables" },
        {"firstState", "q0" },
        {"finalState", "q1" },
        {"errorState", "err" },
        {"q0l", "q1" },
        {"q0u", "q1" },
        {"q1d", "q1" },
        {"q1l", "q1" },
        {"q1u", "q1" }
    };

        Dictionary<string, string> strings = new Dictionary<string, string>()
    {
        {"type", "strings" },
        {"firstState", "q0" },
        {"finalState", "q2" },
        {"errorState", "err" },
        {"q0q", "q1" },
        {"q1s", "q1" },
        {"q1q", "q2" }
    };

        Dictionary<string, string> numbers = new Dictionary<string, string>()
    {
        {"type", "numbers" },
        {"firstState", "q0" },
        {"finalState", "q2" },
        {"errorState", "err" },
        {"q0+", "q1"},
        {"q0-", "q1"},
        {"q0d", "q2"},
        {"q1d", "q2"},
        {"q2d", "q2"},
        {"q2-", "q1"},
        {"q2+", "q1"}
    };

        Dictionary<string, string> lineComment = new Dictionary<string, string>()
{
    {"type", "comment" },
    {"firstState", "q0" },
    {"finalState", "q2" },
    {"errorState", "err" },

    {"q0/", "q1"}, 
    {"q1/", "q2"},
    {"q2c", "q2"} 
   // {"q2n", "q2"}
};

        public RegexMain(string type)
        {
            switch (type)
            {
                case "strings":
                    mainDict = strings;
                    break;
                case "numbers":
                    mainDict = numbers;
                    break;
                case "variables":
                    mainDict = variables;
                    break;
                case "comment":        
                    mainDict = lineComment;
                    break;
            }

            state = mainDict["firstState"];
            finalState = mainDict["finalState"];
            errorState = mainDict["errorState"];
        }

        char convert(char c)
        {
            switch (mainDict["type"])
            {
                case "numbers":
                    if (Char.IsDigit(c))
                    {
                        return 'd';
                    }
                    if (Char.IsLetter(c))
                    {
                        return 'l';
                    }
                    return c;

                case "strings":
                    if (c == '"')
                    {
                        return 'q';
                    }
                    else
                    {
                        return 's';
                    }

                case "variables":
                    if (Char.IsLetter(c))
                    {
                        return 'l';
                    }
                    if (Char.IsDigit(c))
                    {
                        return 'd';
                    }
                    if (c == '_')
                    {
                        return 'u';
                    }
                    return c;

                case "comment":             
                    if (c == '/')
                        return '/';
                  
                    //   if (c == '\n' || c == '\r')
                    //    return 'n';
                    return 'c';             

                default:
                    return c;
            }
        }

        string delta(string currentState, char c)
        {
            string actualState = currentState + convert(c);
          //  Console.WriteLine(actualState);
            if (mainDict.ContainsKey(actualState))
            {
               // Console.WriteLine(mainDict[actualState]);
                return mainDict[actualState];
            }
            return errorState;
        }

        public bool mainLoop()
        {
            Console.WriteLine($"{input}");
            Console.WriteLine(state);
            while (i < input.Length && state != errorState)
            {
                state = delta(state, input[i]);
                Console.WriteLine(state);
                i++;
            }
            if (state != errorState && state == finalState)
            {
                return true;
            }
            else
            {
                return false;
            }
            
        }


    }
}
