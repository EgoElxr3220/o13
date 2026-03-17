using System;
using System.Collections.Generic;
using System.Text;

namespace o13
{
    internal class TreasureChest
    {
        private int Gold { get; set; }

        public void AddGold(int gold)
        {
            Console.WriteLine($"{gold} gold added!");
            Gold += gold;
        }

        public void RemoveGold(int gold)
        {
            Console.WriteLine($"{gold} gold removed!");
            Gold -= gold;
            if (Gold < 0) Gold = 0;
        }

        public void DisplayGold()
        {
            Console.WriteLine($"Current gold: {Gold}");
        }
    }
}
