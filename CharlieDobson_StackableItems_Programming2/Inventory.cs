using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharlieDobson_StackableItems_Programming2
{
    internal class Inventory
    {
        private int _size;

        public InventorySlot[] _items;

        public Inventory(int size)
        {
            _size = size;

            _items = new InventorySlot[_size];

            for(int i = 0; i < _size; i++)
            {
                _items[i] = new InventorySlot();
            }
        }

        public bool AddItem(Item item)
        {
            if(item.IsStackable == true)
            {
                for (int i = 0; i < _items.Length; i++)
                {
                    if (_items[i]._item == null)
                    {
                        _items[i]._item = item;
                        _items[i]._amount++;
                        return true;
                    }
                    else if (_items[i]._item.GetType() == item.GetType())
                    {
                        _items[i]._amount++;
                        return true;
                    }
                    
                    
                }
            }
            else
            {
                for(int i = 0; i < _items.Length; i++)
                {
                    if (_items[i]._item == null)
                    {
                        _items[i]._item = item;
                        _items[i]._amount++;
                        return true;
                    }
                }
            }
                return false;
        }

        public void RemoveItem(int index)
        {
            if (_items[index]._item != null)
            {
                if (_items[index]._item.IsStackable == true && _items[index]._amount > 1)
                {
                    _items[index]._amount--;
                    return;
                }
                else
                {
                    _items[index]._amount--;
                    _items[index]._item = null;
                    return;

                }
            }
            return;
        }
    }
}
