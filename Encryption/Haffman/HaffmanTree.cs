using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheoryInfoLab2.Encryption.Haffman
{
    public class HaffmanTree : Tree<HaffmanNode>
    {
        public HaffmanTree(Dictionary<char, int> frequency) : base(frequency)
        {
        }

        protected override void BuildHafmanTree()
        {
            while (nodes.Count > 1)
            {
                HaffmanNode left = nodes[0];
                HaffmanNode right = nodes[1];

                HaffmanNode newNode = new HaffmanNode(left, right);

                nodes.Remove(left);
                nodes.Remove(right);
                nodes.Add(newNode);

                nodes.Sort();
            }

            root = nodes[0];
            Console.WriteLine(root.Frequency);
        }

        protected override void CreateListNodes(Dictionary<char, int> frequency)
        {
            foreach (var pair in frequency)
            {
                nodes.Add(new HaffmanNode(pair.Key, pair.Value));
            }
        }
    }
}
