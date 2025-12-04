using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borbas_Peter_ForditoProgBeadando
{
    internal class Node
    {
        public string Name;             
        public string Value;             
        public List<Node> Children; 

        public Node(string name, string value="")
        {
            Name = name;
            Value = value;
            Children = new List<Node>();
        }
    }

}
