using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheoryInfoLab2.Encryption.ShannonFano
{
    public class ShannonFanoNode : Node
    {
        public ShannonFanoNode(char symbol, int frequency) : base(symbol, frequency)
        {
        }

        public ShannonFanoNode(Node left, Node right) : base(left, right)
        {

        }

        public ShannonFanoNode(List<ShannonFanoNode> nodes, int totalFrequency)
        {
            Symbol = char.MinValue;
            if (nodes.Count == 1)
            {
                Symbol = nodes[0].Symbol;
                Frequency = nodes[0].Frequency;
                Left = null;
                Right = null;
            }
            else if (nodes.Count == 2)
            {                
                var left = nodes[0];
                var right = nodes[1];

                Frequency = right.Frequency + left.Frequency;
                Right = right;
                Left = left;
            }
            else
            {
                int index = 0;
                int currentFrequency = 0;
                for (index  = 0; index < nodes.Count; index++)
                {
                    currentFrequency += nodes[index].Frequency;
                    float del = ((float)totalFrequency / currentFrequency) - 2;
                    if (Math.Abs(del) < 0.3 || (currentFrequency > totalFrequency / 2))
                        break;
                }
                List<ShannonFanoNode> leftList = nodes.GetRange(0, index+1);
                nodes.RemoveRange(0, index+1);

                Left = new ShannonFanoNode(leftList, currentFrequency);
                Right = new ShannonFanoNode(nodes, totalFrequency - currentFrequency);
            }
        }
    }
}
