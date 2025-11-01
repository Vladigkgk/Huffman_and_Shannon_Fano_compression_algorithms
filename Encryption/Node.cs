using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheoryInfoLab2.Encryption
{
    public class Node : IComparable
    {
        public char Symbol { get; protected set; }   
        public int Frequency { get; protected set; }

        public Node Right { get; protected set; }
        public Node Left { get; protected set; }

        public Node()
        {

        }

        public Node(char symbol, int frequency)
        {
            Symbol = symbol;
            Frequency = frequency;

            Right = null;
            Left = null;
        }

        public Node(Node left, Node right)
        {
            Symbol = char.MinValue;
            Frequency = right.Frequency + left.Frequency;
            Right = right;
            Left = left;
        }

        public int CompareTo(object obj)
        {
            Node node = obj as Node;
            return Frequency.CompareTo(node.Frequency);
        }

        public void SetTable(string code, Dictionary<char, string> TableHafman)
        {
            if (Symbol != char.MinValue)
                TableHafman.Add(Symbol, code);

            if (Left != null)
                Left.SetTable(code + "0", TableHafman);

            if (Right != null)
                Right.SetTable(code + "1", TableHafman);
        }

        public void Decode(StringBuilder code, StringBuilder message, int index)
        {
            if (Symbol != char.MinValue)
            {
                message.Append(Symbol);
                code.Remove(0, index);
                return;
            }

            if (code[index] == '0')
                Left.Decode(code, message, index + 1);
            else
                Right.Decode(code, message, index + 1);
        }
    }
}
