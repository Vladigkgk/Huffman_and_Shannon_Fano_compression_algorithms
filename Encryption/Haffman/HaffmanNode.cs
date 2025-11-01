using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheoryInfoLab2.Encryption.Haffman
{
    public class HaffmanNode : Node
    {
        public HaffmanNode(char symbol, int frequency) : base(symbol, frequency)
        {
            
        }

        public HaffmanNode(Node left, Node right) : base(left, right)
        {

        }
    }
}
