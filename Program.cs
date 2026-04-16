using System;
using System.Collections.Generic;

public class Entry<K, V>
{
    public K Key;
    public V Value;
    public Entry(K key, V value) { Key = key; Value = value; }
}

public class MyTreeMap<K, V>
{
    private class Node
    {
        public K key;
        public V val;
        public Node left;
        public Node right;
        public Node(K k, V v) { key = k; val = v; }
    }
    private Node root;
    private int sz;
    private IComparer<K> cmp;
    public MyTreeMap() { cmp = Comparer<K>.Default; }
    public MyTreeMap(IComparer<K> c) { cmp = c ?? Comparer<K>.Default; }
    public void Clear() { root = null; sz = 0; }
    public bool ContainsKey(K key)
    {
        if (key == null) throw new ArgumentNullException("key");
        return Find(key) != null;
    }
    private Node Find(K key)
    {
        Node cur = root;
        while (cur != null)
        {
            int res = cmp.Compare(key, cur.key);
            if (res == 0) return cur;
            if (res < 0) cur = cur.left;
            else cur = cur.right;
        }
        return null;
    }
    public bool ContainsValue(V value) { return HasVal(root, value); }
    private bool HasVal(Node n, V value)
    {
        if (n == null) return false;
        if (EqualityComparer<V>.Default.Equals(n.val, value)) return true;
        return HasVal(n.left, value) || HasVal(n.right, value);
    }
    public List<Entry<K, V>> EntrySet()
    {
        List<Entry<K, V>> res = new List<Entry<K, V>>();
        AddAll(root, res);
        return res;
    }
    private void AddAll(Node n, List<Entry<K, V>> list)
    {
        if (n == null) return;
        AddAll(n.left, list);
        list.Add(new Entry<K, V>(n.key, n.val));
        AddAll(n.right, list);
    }
    public V Get(K key)
    {
        if (key == null) throw new ArgumentNullException("key");
        Node n = Find(key);
        return n == null ? default(V) : n.val;
    }
    public bool IsEmpty() { return sz == 0; }
    public List<K> KeySet()
    {
        List<K> res = new List<K>();
        AddKeys(root, res);
        return res;
    }
    private void AddKeys(Node n, List<K> list)
    {
        if (n == null) return;
        AddKeys(n.left, list);
        list.Add(n.key);
        AddKeys(n.right, list);
    }
    public V Put(K key, V value)
    {
        if (key == null) throw new ArgumentNullException("key");
        V old = default(V);
        root = Insert(root, key, value, ref old);
        return old;
    }
    private Node Insert(Node n, K key, V value, ref V old)
    {
        if (n == null) { sz++; return new Node(key, value); }
        int res = cmp.Compare(key, n.key);
        if (res == 0) { old = n.val; n.val = value; return n; }
        if (res < 0) n.left = Insert(n.left, key, value, ref old);
        else n.right = Insert(n.right, key, value, ref old);
        return n;
    }
    public V Remove(K key)
    {
        if (key == null) throw new ArgumentNullException("key");
        V old = default(V);
        root = Delete(root, key, ref old);
        return old;
    }
    private Node Delete(Node n, K key, ref V old)
    {
        if (n == null) return null;
        int res = cmp.Compare(key, n.key);
        if (res < 0) n.left = Delete(n.left, key, ref old);
        else if (res > 0) n.right = Delete(n.right, key, ref old);
        else
        {
            old = n.val;
            sz--;
            if (n.left == null) return n.right;
            if (n.right == null) return n.left;
            Node min = GetMin(n.right);
            n.key = min.key;
            n.val = min.val;
            n.right = Delete(n.right, min.key, ref old);
        }
        return n;
    }
    private Node GetMin(Node n)
    {
        while (n.left != null) n = n.left;
        return n;
    }
    public int Size() { return sz; }
    public K FirstKey()
    {
        if (sz == 0) throw new InvalidOperationException("Map пустой");
        Node n = root;
        while (n.left != null) n = n.left;
        return n.key;
    }
    public K LastKey()
    {
        if (sz == 0) throw new InvalidOperationException("Map пустой");
        Node n = root;
        while (n.right != null) n = n.right;
        return n.key;
    }
    public MyTreeMap<K, V> HeadMap(K end)
    {
        if (end == null) throw new ArgumentNullException("end");
        MyTreeMap<K, V> res = new MyTreeMap<K, V>(cmp);
        AddHead(root, end, res);
        return res;
    }
    private void AddHead(Node n, K end, MyTreeMap<K, V> m)
    {
        if (n == null) return;
        if (cmp.Compare(n.key, end) < 0)
        {
            m.Put(n.key, n.val);
            AddHead(n.left, end, m);
            AddHead(n.right, end, m);
        }
        else AddHead(n.left, end, m);
    }
    public MyTreeMap<K, V> SubMap(K start, K end)
    {
        if (start == null || end == null) throw new ArgumentNullException();
        if (cmp.Compare(start, end) >= 0) throw new ArgumentException("start >= end");
        MyTreeMap<K, V> res = new MyTreeMap<K, V>(cmp);
        AddSub(root, start, end, res);
        return res;
    }
    private void AddSub(Node n, K start, K end, MyTreeMap<K, V> m)
    {
        if (n == null) return;
        int cs = cmp.Compare(n.key, start);
        int ce = cmp.Compare(n.key, end);
        if (cs >= 0 && ce < 0)
        {
            m.Put(n.key, n.val);
            AddSub(n.left, start, end, m);
            AddSub(n.right, start, end, m);
        }
        else if (cs < 0) AddSub(n.right, start, end, m);
        else AddSub(n.left, start, end, m);
    }
    public MyTreeMap<K, V> TailMap(K start)
    {
        if (start == null) throw new ArgumentNullException("start");
        MyTreeMap<K, V> res = new MyTreeMap<K, V>(cmp);
        AddTail(root, start, res);
        return res;
    }
    private void AddTail(Node n, K start, MyTreeMap<K, V> m)
    {
        if (n == null) return;
        if (cmp.Compare(n.key, start) > 0)
        {
            m.Put(n.key, n.val);
            AddTail(n.left, start, m);
            AddTail(n.right, start, m);
        }
        else AddTail(n.right, start, m);
    }
    private Node GetLower(K key)
    {
        Node res = null;
        Node cur = root;
        while (cur != null)
        {
            int c = cmp.Compare(key, cur.key);
            if (c > 0) { res = cur; cur = cur.right; } else cur = cur.left;
        }
        return res;
    }
    public Entry<K, V> LowerEntry(K key)
    {
        if (key == null) throw new ArgumentNullException("key");
        Node n = GetLower(key);
        return n == null ? null : new Entry<K, V>(n.key, n.val);
    }
    private Node GetFloor(K key)
    {
        Node res = null;
        Node cur = root;
        while (cur != null)
        {
            int c = cmp.Compare(key, cur.key);
            if (c < 0) cur = cur.left;
            else { res = cur; cur = cur.right; }
        }
        return res;
    }
    public Entry<K, V> FloorEntry(K key)
    {
        if (key == null) throw new ArgumentNullException("key");
        Node n = GetFloor(key);
        return n == null ? null : new Entry<K, V>(n.key, n.val);
    }
    private Node GetHigher(K key)
    {
        Node res = null;
        Node cur = root;
        while (cur != null)
        {
            int c = cmp.Compare(key, cur.key);
            if (c < 0) { res = cur; cur = cur.left; } else cur = cur.right;
        }
        return res;
    }
    public Entry<K, V> HigherEntry(K key)
    {
        if (key == null) throw new ArgumentNullException("key");
        Node n = GetHigher(key);
        return n == null ? null : new Entry<K, V>(n.key, n.val);
    }
    private Node GetCeil(K key)
    {
        Node res = null;
        Node cur = root;
        while (cur != null)
        {
            int c = cmp.Compare(key, cur.key);
            if (c > 0) cur = cur.right;
            else { res = cur; cur = cur.left; }
        }
        return res;
    }
    public Entry<K, V> CeilingEntry(K key)
    {
        if (key == null) throw new ArgumentNullException("key");
        Node n = GetCeil(key);
        return n == null ? null : new Entry<K, V>(n.key, n.val);
    }
    public K LowerKey(K key)
    {
        Entry<K, V> e = LowerEntry(key);
        return e == null ? default(K) : e.Key;
    }
    public K FloorKey(K key)
    {
        Entry<K, V> e = FloorEntry(key);
        return e == null ? default(K) : e.Key;
    }
    public K HigherKey(K key)
    {
        Entry<K, V> e = HigherEntry(key);
        return e == null ? default(K) : e.Key;
    }
    public K CeilingKey(K key)
    {
        Entry<K, V> e = CeilingEntry(key);
        return e == null ? default(K) : e.Key;
    }
    public Entry<K, V> PollFirstEntry()
    {
        if (sz == 0) return null;
        Node min = root;
        Node p = null;
        while (min.left != null) { p = min; min = min.left; }
        Entry<K, V> e = new Entry<K, V>(min.key, min.val);
        if (p == null) root = root.right;
        else p.left = min.right;
        sz--;
        return e;
    }
    public Entry<K, V> PollLastEntry()
    {
        if (sz == 0) return null;
        Node max = root;
        Node p = null;
        while (max.right != null) { p = max; max = max.right; }
        Entry<K, V> e = new Entry<K, V>(max.key, max.val);
        if (p == null) root = root.left;
        else p.right = max.left;
        sz--;
        return e;
    }
    public Entry<K, V> FirstEntry()
    {
        if (sz == 0) return null;
        Node n = root;
        while (n.left != null) n = n.left;
        return new Entry<K, V>(n.key, n.val);
    }
    public Entry<K, V> LastEntry()
    {
        if (sz == 0) return null;
        Node n = root;
        while (n.right != null) n = n.right;
        return new Entry<K, V>(n.key, n.val);
    }
}

class Program
{
    static void Main()
    {
        MyTreeMap<string, string> m = new MyTreeMap<string, string>();
        while (true)
        {
            Console.Clear();
            Console.WriteLine("MyTreeMap тест");
            Console.WriteLine("размер: " + m.Size());
            Console.WriteLine("1 put  2 get  3 remove  4 containsKey  5 containsValue");
            Console.WriteLine("6 entrySet  7 keySet  8 clear  9 isEmpty  10 size");
            Console.WriteLine("11 firstKey  12 lastKey");
            Console.WriteLine("13 headMap  14 subMap  15 tailMap");
            Console.WriteLine("16 lowerEntry  17 floorEntry  18 higherEntry  19 ceilingEntry");
            Console.WriteLine("20 lowerKey  21 floorKey  22 higherKey  23 ceilingKey");
            Console.WriteLine("24 pollFirstEntry  25 pollLastEntry  26 firstEntry  27 lastEntry");
            Console.WriteLine("0 выйти");
            Console.Write("выбор: ");
            string inp = Console.ReadLine();
            try
            {
                int ch = int.Parse(inp);
                if (ch == 0) return;
                if (ch == 1)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    Console.Write("val: "); string v = Console.ReadLine();
                    m.Put(k, v);
                }
                else if (ch == 2)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    Console.WriteLine(m.Get(k));
                }
                else if (ch == 3)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    Console.WriteLine(m.Remove(k));
                }
                else if (ch == 4)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    Console.WriteLine(m.ContainsKey(k));
                }
                else if (ch == 5)
                {
                    Console.Write("val: "); string v = Console.ReadLine();
                    Console.WriteLine(m.ContainsValue(v));
                }
                else if (ch == 6)
                {
                    foreach (var e in m.EntrySet()) Console.WriteLine(e.Key + "->" + e.Value);
                }
                else if (ch == 7)
                {
                    foreach (var k in m.KeySet()) Console.WriteLine(k);
                }
                else if (ch == 8) m.Clear();
                else if (ch == 9) Console.WriteLine(m.IsEmpty());
                else if (ch == 10) Console.WriteLine(m.Size());
                else if (ch == 11) Console.WriteLine(m.FirstKey());
                else if (ch == 12) Console.WriteLine(m.LastKey());
                else if (ch == 13)
                {
                    Console.Write("end: "); string e = Console.ReadLine();
                    Print(m.HeadMap(e));
                }
                else if (ch == 14)
                {
                    Console.Write("start: "); string s = Console.ReadLine();
                    Console.Write("end: "); string e = Console.ReadLine();
                    Print(m.SubMap(s, e));
                }
                else if (ch == 15)
                {
                    Console.Write("start: "); string s = Console.ReadLine();
                    Print(m.TailMap(s));
                }
                else if (ch == 16)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    var e = m.LowerEntry(k);
                    Console.WriteLine(e == null ? "null" : e.Key + "->" + e.Value);
                }
                else if (ch == 17)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    var e = m.FloorEntry(k);
                    Console.WriteLine(e == null ? "null" : e.Key + "->" + e.Value);
                }
                else if (ch == 18)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    var e = m.HigherEntry(k);
                    Console.WriteLine(e == null ? "null" : e.Key + "->" + e.Value);
                }
                else if (ch == 19)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    var e = m.CeilingEntry(k);
                    Console.WriteLine(e == null ? "null" : e.Key + "->" + e.Value);
                }
                else if (ch == 20)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    Console.WriteLine(m.LowerKey(k) ?? "null");
                }
                else if (ch == 21)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    Console.WriteLine(m.FloorKey(k) ?? "null");
                }
                else if (ch == 22)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    Console.WriteLine(m.HigherKey(k) ?? "null");
                }
                else if (ch == 23)
                {
                    Console.Write("key: "); string k = Console.ReadLine();
                    Console.WriteLine(m.CeilingKey(k) ?? "null");
                }
                else if (ch == 24)
                {
                    var e = m.PollFirstEntry();
                    Console.WriteLine(e == null ? "null" : e.Key + "->" + e.Value);
                }
                else if (ch == 25)
                {
                    var e = m.PollLastEntry();
                    Console.WriteLine(e == null ? "null" : e.Key + "->" + e.Value);
                }
                else if (ch == 26)
                {
                    var e = m.FirstEntry();
                    Console.WriteLine(e == null ? "null" : e.Key + "->" + e.Value);
                }
                else if (ch == 27)
                {
                    var e = m.LastEntry();
                    Console.WriteLine(e == null ? "null" : e.Key + "->" + e.Value);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ошибка: " + ex.Message);
            }
            Console.WriteLine("нажмите enter");
            Console.ReadLine();
        }
    }
    static void Print(MyTreeMap<string, string> mm)
    {
        if (mm.IsEmpty()) { Console.WriteLine("пусто"); return; }
        foreach (var e in mm.EntrySet()) Console.WriteLine(e.Key + "->" + e.Value);
    }
}