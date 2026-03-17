using o13;
internal class Program
{
    private static void Main(string[] args)
    {
        TreasureChest chest = new TreasureChest();
        chest.AddGold(77);
        chest.RemoveGold(78);
        chest.DisplayGold();
    }
}