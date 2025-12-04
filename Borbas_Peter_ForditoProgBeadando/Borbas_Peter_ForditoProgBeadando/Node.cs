using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borbas_Peter_ForditoProgBeadando
{
    internal class Node
    {
        public string Name;               // Nemterminális / szerep neve (pl. "Program", "Deklaráció", "While", "ID")
        public string Value;              // Opcionális extra (pl. "TKN_INT", "TKN_05")
        public List<Node> Children; // Gyerek csomópontok

        public Node(string name, string value = "")
        {
            Name = name;
            Value = value;
            Children = new List<Node>();
        }
    }

}
