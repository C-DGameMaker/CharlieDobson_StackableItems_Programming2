using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharlieDobson_StackableItems_Programming2
{
    internal class Program
    {
        public static  Inventory inventory = new Inventory(4);
        static void Main(string[] args)
        {
            while (true)
            {
                PrintInventory();
                InventoryManagment();
               
            }
        }

        static void InventoryManagment()
        {
            ConsoleKey consolekey = ConsoleKey.NoName;
            while (consolekey == ConsoleKey.NoName)
            {
                consolekey = Console.ReadKey(true).Key;

                if (consolekey == ConsoleKey.D0)
                {
                    for (int i = 0; i < inventory._items.Length; i++)
                    {
                        inventory.RemoveItem(i);
                        ClearQueue();
                    }
                }
                else if (consolekey == ConsoleKey.D1)
                {
                    inventory.AddItem(new Coin());
                    ClearQueue();
                }
                else if (consolekey == ConsoleKey.D2)
                {
                    inventory.AddItem(new WizardHat());
                    ClearQueue();
                }
                else if (consolekey == ConsoleKey.D3)
                {
                    inventory.AddItem(new GreatSword());
                    ClearQueue();
                }
                else if(consolekey == ConsoleKey.Q)
                {
                    inventory.RemoveItem(0);
                    ClearQueue();
                }
                else if (consolekey == ConsoleKey.W)
                {
                    inventory.RemoveItem(1);
                    ClearQueue();
                }
                else if (consolekey == ConsoleKey.E)
                {
                    inventory.RemoveItem(2);
                    ClearQueue();
                }
                else if (consolekey == ConsoleKey.R)
                {
                    inventory.RemoveItem(3);
                    ClearQueue();
                }
                else
                {
                    consolekey = ConsoleKey.NoName;
                    ClearQueue();
                }

            }
        }

        static void PrintInventory()
        {
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("       INVENTORY");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            for (int i = 0; i < inventory._items.Length; i++)
            {
                Console.WriteLine($"SLOT {i+1}: {inventory._items[i]._item} X {inventory._items[i]._amount}");
            }
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("Hit 1, 2, 3, to add either a coin, a hat, or a sword. Hit 0 to remove all items. Hit Q,W,E,R to remove items from slot 1, 2, 3, or 4");
        }

        static void ClearQueue()
        {
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
        }

    }
}
