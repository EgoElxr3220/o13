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
            if (Gold >= gold)
            {
                Console.WriteLine($"{gold} gold removed!");
                Gold -= gold;
            }
            else if (Gold < gold)
            {
                Console.WriteLine("Cannot remove more gold than the chest contains!");
                Gold = 0;
            }
        }

        public void DisplayGold()
        {
            Console.WriteLine($"Current gold: {Gold}");
        }
    }
}
