using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Borbas_Peter_ForditoProgBeadando
{
    internal class SourceHandler
    {

        string sourceFile = "source.txt";
        public string sourceText = "";
        string destinationFile = "clean.txt";

        public void openFile()
        {

            using (StreamReader sr = new StreamReader(sourceFile))
            {
                // while(!sr.EndOfStream)
                sourceText = sr.ReadToEnd();

            }


        }


        public void saveContent(string text)
        {

            using (StreamWriter sw = new StreamWriter(destinationFile))
            {
                sw.Write(text);
            }


        }

        Dictionary<string, string> replacments = new Dictionary<string, string>()
    {
        {"  ", " "},
        {" .", "."},
        {"// ", "//"},
    };

        Dictionary<string, string> clearings = new Dictionary<string, string>()
    {
       // {" ", String.Empty},
       {"{ ", "{"},
       {" }", "}"},
       {" =", "="},
       {"= ", "="},
       {"+ ", "+"},
       {" +", "+"},
        {"\n",String.Empty},
        {"\r",String.Empty},

    };

        public void replaceText()
        {
            foreach (var x in replacments)
            {
                while (sourceText.Contains(x.Key))
                {
                    sourceText = sourceText.Replace(x.Key, x.Value);
                }
            }
        }

        public void clearText()
        {
            int i = 0;
         

            while (i < sourceText.Length)
            {
                char c = sourceText[i];

                if (c == '/' && i + 1 < sourceText.Length && sourceText[i + 1] == '/')
                {
                    int start = i;
                    i += 2;
                    while (i < sourceText.Length && sourceText[i] != '\n')
                        i++;

                 
                    sourceText = sourceText.Remove(start, i - start +1);
                    i = 0;
                    continue;
                }
                i++;

            }

            foreach (var x in clearings)
            {
                while (sourceText.Contains(x.Key))
                {
                    sourceText = sourceText.Replace(x.Key, x.Value);
                }
            }



        }
        }
    }
