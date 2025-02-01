using System.Diagnostics;
using spotify;

namespace ADS {
    interface IPriorityItem<T> {
        int Priority {
            get;
            set;
        }
    }

    

    class PriorityTree<T> where T: IPriorityItem<T> {
        private T Item;
        private PriorityTree<T> ?Left;
        private int LeftSum;
        private PriorityTree<T> ?Right;
        private int RightSum;
        private int Tag;

        public int Total {
            get {
                return LeftSum + Item.Priority + Tag + RightSum;
            }
        }

        private PriorityTree(T item, PriorityTree<T> ?left, PriorityTree<T> ?right) {
            Item = item;

            Left = left;
            LeftSum = left == null ? 0 : left.Total;

            Right = right;
            RightSum = right == null ? 0 : right.Total;

            Tag = 0;
        }

        public static PriorityTree<T>? CreateTree(T[] items) {
            
            return items.Length > 0 ? CreateTreeRec(items, 0, items.Length - 1) : null;
        }

        private static PriorityTree<T> CreateTreeRec(T[] items, int l, int r) {
            int mid = (l + r) / 2;
            T item = items[mid];
            item.Priority = 1;
        
            PriorityTree<T> ?left = mid + 1 <= r ? CreateTreeRec(items, mid + 1, r) : null;
            PriorityTree<T> ?right = mid - 1 >= l ? CreateTreeRec(items, l, mid - 1) : null;

            return new PriorityTree<T>(item, left, right);
        }

        public T Search(int choice, bool extract=false) {
            PropagatePriority();
        
            T result;
            if (LeftSum < choice && choice <= LeftSum + Item.Priority) {
                if (extract) Item.Priority = 0;
                result = Item;
            } else if (choice <= LeftSum) {
                Debug.Assert(Left != null);
                result = Left.Search(choice, extract);
                LeftSum = Left == null ? 0 : Left.Total;
            } else {
                Debug.Assert(Right != null);
                result = Right.Search(choice - Item.Priority - LeftSum, extract);
                RightSum = Right == null ? 0 : Right.Total;
            }

            return result;
        }

        public T Extract(int choice) {
            T result = Search(choice, true);
            Tag++;
            return result;
        }

        private void PropagatePriority() {
            Item.Priority += Tag;
            if (Left != null) Left.Tag += Tag;
            if (Right != null) Right.Tag += Tag;
            Tag = 0;
        }

        public override string ToString() {
            string result = "";
            result += Left == null ? "" : Left.ToString();
            result += "";
            result += Right == null ? "" : Right.ToString();

            return result;
        }
    }

    public class EmptyPriorityHeapException : Exception {
        public EmptyPriorityHeapException() : base() {}
        public EmptyPriorityHeapException(string message) : base(message) {}
        public EmptyPriorityHeapException(string message, Exception parent) : base(message, parent) {}
    }
    
    public class PriorityHeap<T> {
        
        class PriorityItem<A> : IPriorityItem<A> {
            public int Priority {
                get;
                set;
            }
            public A Item;
            public int Tag;
            public int LeftSum;
            public int RightSum;
            public int Total {
                get {
                    return LeftSum + Priority + Tag + RightSum;
                }
            }
            public PriorityItem(A item) {
                Item = item;
                Priority = 1;
                Tag = 0;
                LeftSum = 0;
                RightSum = 0;
            }
        }
        private List<PriorityItem<T>> Items;
        private int Current;
        private PriorityItem<T> Item {
            get {
                return Items[Current];
            }
        }
        public bool Empty {
            get {
                return Items.Count == 0;
            }
        }
        public int Max {
            get {
                return Item.Total;
            }
        }
        private int Left {
            get {
                return Current * 2 + 1;;
            }
        }
        private int Right {
            get {
                return Current * 2 + 2;
            }
        }
        private int Parent {
            get {
                return (Current - 1) / 2;
            }
        }
        private bool extract;
        public PriorityHeap(T[] items) {
            PriorityItem<T>[] tmp = new PriorityItem<T>[items.Length];
            for (Current = items.Length - 1; Current >= 0; Current--) {
                PriorityItem<T> item = tmp[Current] = new PriorityItem<T>(items[Current]);
                if (Left < tmp.Length) item.LeftSum = tmp[Left].Total;
                if (Right < tmp.Length) item.RightSum = tmp[Right].Total;
            }
            Items = [.. tmp];
            extract = false;
            Current = 0;
        }
        public T Search(int choice) {
            if (Empty) throw new EmptyPriorityHeapException();

            return SearchRec(choice);
        }
        private T SearchRec(int choice) {
            PropagatePriority();
            T result;

            if (choice > Item.LeftSum && choice <= Item.Priority + Item.LeftSum) {
                if (extract) Item.Priority = 0;
                return Item.Item;
            } else if (choice <= Item.LeftSum) {
                Current = Left;
                result = SearchRec(choice);
                Current = Parent;
                Item.LeftSum = Items[Left].Total;
            } else {
                choice -= Item.LeftSum + Item.Priority;
                Current = Right;
                result = SearchRec(choice);
                Current = Parent;
                Item.RightSum = Items[Right].Total;
            }

            return result;
        }
        public T Extract(int choice) {
            extract = true;
            T result = Search(choice);
            extract = false;
            Item.Tag++;
            return result;
        }
        public void AddItem(T item) {
            Items.Add(new PriorityItem<T>(item));
            Current = Items.Count - 1;
            int prev = Current;
            for (Current = Parent; Current >= 0; Current = Parent) {
                if (prev == Left) {
                    Item.LeftSum++;
                } else {
                    Item.RightSum++;
                }
                prev = Current;
            }
            Current = 0;
        }
        private void PropagatePriority() {
            if (Left < Items.Count) {
                Items[Left].Tag += Item.Tag;
                Item.LeftSum = Items[Left].Total;
            }

            if (Right < Items.Count) {
                Items[Right].Tag += Item.Tag;
                Item.RightSum = Items[Right].Total;
            }

            
            Item.Priority += Item.Tag;
            Item.Tag = 0;
        }
        private void TotalPropagation() {
            PropagatePriority();
            if (Left < Items.Count) {
                Current = Left;
                TotalPropagation();
                Current = Parent;
            }

            if (Right < Items.Count) {
                Current = Right;
                TotalPropagation();
                Current = Parent;
            }
        }
        public override string ToString() {
            int row;
            int counter = row = 1;
            string result = "";

            TotalPropagation();
            foreach(PriorityItem<T> item in Items) {
                Debug.Assert(item.Item != null);
                result += item.Item.ToString();
                result += string.Format("[{0}]", item.Priority);
                counter--;
                if (counter == 0) {
                    counter = row *= 2;
                    result += "\n";
                } else {
                    result += " | ";
                }
            }
            if (result == "") return result;
            return result[result.Length - 1] == '\n' ? result.Substring(0, result.Length - 1) : result;
        }
    }
}
