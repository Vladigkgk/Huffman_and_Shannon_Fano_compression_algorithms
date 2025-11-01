using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheoryInfoLab2.Encryption.ShannonFano
{
    public class ShannonFanoTree : Tree<ShannonFanoNode>
    {
        private int _totalFrequences = 0;

        public ShannonFanoTree(Dictionary<char, int> frequency) : base(frequency)
        {
        }

        protected override void BuildHafmanTree()
        {
            root = new ShannonFanoNode(nodes, _totalFrequences);
        }

        protected override void CreateListNodes(Dictionary<char, int> frequency)
        {
            foreach (var pair in frequency)
            {
                _totalFrequences += pair.Value;
                nodes.Add(new ShannonFanoNode(pair.Key, pair.Value));
            }
        }
    }
}
