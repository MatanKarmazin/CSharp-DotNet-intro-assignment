using System;
using Ex01_02;

namespace Ex01_03
{
    class Program
    {
        static void Main()
        {
            int treeHeight = GetInputFromUser.GetTreeHeight();
            StaticPrintTree.PrintNumberTree(treeHeight);
        }
    }
}