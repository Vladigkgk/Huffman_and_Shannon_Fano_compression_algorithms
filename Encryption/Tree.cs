using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheoryInfoLab2.Encryption.Haffman;

namespace TheoryInfoLab2.Encryption
{
    public abstract class Tree<TTypeNode> where TTypeNode : Node
    {
        protected List<TTypeNode> nodes = new List<TTypeNode>();
        protected Dictionary<char, string> Table = new Dictionary<char, string>();
        public TTypeNode root { get; protected set; }

        public Tree(Dictionary<char, int> frequency)
        {

            CreateListNodes(frequency);

            nodes.Sort();

            BuildHafmanTree();
            BuildTableHafman();
        }

        public string Encode(string message)
        {
            string codeMessage = message;

            foreach (var pair in Table)
            {
                codeMessage = codeMessage.Replace(pair.Key.ToString(), pair.Value);
            }

            return codeMessage;
        }

        public string Decode2(string cryptMessage)
        {
            StringBuilder message = new StringBuilder();
            StringBuilder code = new StringBuilder(cryptMessage + " ");
            while (code.Length > 1)
            {
                root.Decode(code, message, 0);
            }

            return message.ToString();
        }

        protected abstract void CreateListNodes(Dictionary<char, int> frequency);
        protected abstract void BuildHafmanTree();

        private void BuildTableHafman()
        {
            root.SetTable("", Table);

            foreach (var row in Table)
            {
                Console.WriteLine($"{row.Key} - {row}");
            }
        }
    }
}
