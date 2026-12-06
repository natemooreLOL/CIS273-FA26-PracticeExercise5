namespace PracticeExercise5;

public class BinarySearchTree<T> : IBinarySearchTree<T>
{
    private BinarySearchTreeNode<T>? Root { get; set; }

    public bool IsEmpty => Root == null;

    public int Count {get; private set; }

    public int Height {
       get
        {
          throw new NotImplementedException();  
        } 
    }

    private int HeightRecursive( BinarySearchTreeNode<T>? node) {
        throw new NotImplementedException(); 
    }

    public void Add(int key, T value)
    {
        if(IsEmpty)
        {
            Root = new BinarySearchTreeNode<T>(key,value);
            Count++;
        }
        else
        {
            AddRecursive(key, value, Root);
        }

    }

    private void AddRecursive(int key, T value, BinarySearchTreeNode<T> parent) 
    {
        if(key < parent.Key)
        {
            if(parent.Left == null)
            {
                var newNode = new BinarySearchTreeNode<T>(key,value);
                parent.Left = newNode;
                newNode.Parent = parent;
                Count++;
            }
            else
            {
                AddRecursive(key, value, parent.Left);
            }
        }
        else if(key > parent.Key)
        {
            if(parent.Right == null)
            {
                var newNode = new BinarySearchTreeNode<T>(key,value);
                parent.Right = newNode;
                newNode.Parent = parent;
                Count++;
            }
            else
            {
                AddRecursive(key, value, parent.Right);
            }
        }
        else
        {
            parent.Value = value;
        }
    }

    public void Clear()
    {
        Root = null;
        Count = 0;
    }

    public void Remove(int key)
    {
        var nodeToRemove = GetNode(key);
        if(nodeToRemove == null)
        {
            throw new KeyNotFoundException();
        }
        Remove(nodeToRemove);
    }

    private void Remove(BinarySearchTreeNode<T> nodeToRemove)
    {
        var parent = nodeToRemove.Parent;

        if(nodeToRemove.Left == null && nodeToRemove.Right == null)
        {
            Count--;
            if (parent == null)
            {
                Root = null;
                return;
            }
            if(parent.Left == nodeToRemove)
            {
                parent.Left = null;
                return;
            }
            if(parent.Right == nodeToRemove)
            {
                parent.Right = null;
                return;
            }
        }
        if(nodeToRemove.Left == null || nodeToRemove.Right == null)
        {
            Count--;

            var child = nodeToRemove.Left ?? nodeToRemove.Right;
            child.Parent = parent;
            if(parent == null)
            {
                Root = child;
                return;
            }
            if (parent.Left == nodeToRemove)
            {
                parent.Left = child;
            }
            else
            {
                parent.Right = child;
            }
            return;
        }
        BinarySearchTreeNode<T> successor = GetNode(NextKey(nodeToRemove.Key).Value);
        nodeToRemove.Key = successor.Key;
        nodeToRemove.Value = successor.Value;
        Remove(successor);
    }

    public T Search(int key)
    {
        var node = GetNode(key);
        if(node is null)
        {
            throw new KeyNotFoundException();
        }
        return node.Value;
    }

    public void Update(int key, T value)
    {
        Add(key,value);
    }

    private BinarySearchTreeNode<T>? GetNode(int key)
    {
        if (IsEmpty)
        {
            return null;
        }
        return GetNodeRecursive(key, Root);
    }

    private BinarySearchTreeNode<T>? GetNodeRecursive(int key, BinarySearchTreeNode<T>? node) 
    {
        if(node is null)
        {
            return null;
        }
        if(key == node.Key)
        {
            return node;
        }
        if(key < node.Key)
        {
            return GetNodeRecursive(key, node.Left);
        }
        else
        {
            return GetNodeRecursive(key, node.Right);
        }
    }

    public bool Contains(int key)
    {
        return GetNode(key) != null;
    }

     public List<int> InOrderKeys {
        get {
            var keys = new List<int>();
            InOrderKeyRecursive(Root,keys);
            return keys;
        }
    }

    private void InOrderKeyRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        if(node is null)
        {
            return;
        }
        InOrderKeyRecursive(node.Left, keys);
        keys.Add(node.Key);
        InOrderKeyRecursive(node.Right, keys);
    }

    public List<int> PreOrderKeys
    {
        get {
            var keys = new List<int>();
            PreOrderKeyRecursive(Root,keys);
            return keys;
        }
    }
    private void PreOrderKeyRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        if(node is null)
        {
            return;
        }
        keys.Add(node.Key);
        InOrderKeyRecursive(node.Left, keys);
        InOrderKeyRecursive(node.Right, keys);
    }
    public List<int> PostOrderKeys
    {
        get {
            var keys = new List<int>();
            PostOrderKeyRecursive(Root,keys);
            return keys;
        }
    }
    private void PostOrderKeyRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        if(node is null)
        {
            return;
        }
        InOrderKeyRecursive(node.Left, keys);
        InOrderKeyRecursive(node.Right, keys);
        keys.Add(node.Key);
    }
    

    /* ADVANCED METHODS and PROPERTIES */ 

    public int? MinKey => throw new NotImplementedException();

    public int? MaxKey => throw new NotImplementedException();

    public Tuple<int, T>? Min => throw new NotImplementedException(); 

    public Tuple<int, T>? Max => throw new NotImplementedException();

    public double? MedianKey => throw new NotImplementedException();
    

    private BinarySearchTreeNode<T> MaxNode(BinarySearchTreeNode<T> node)
    {
        throw new NotImplementedException();
    }

    private BinarySearchTreeNode<T> MinNode(BinarySearchTreeNode<T> node)
    {
        throw new NotImplementedException();
    }

    public int? NextKey(int key)
    {
        throw new NotImplementedException();
    }

    public int? PrevKey(int key)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Return all keys between min and max (inclusive), in ascending order.
    /// Returns an empty list if no keys match, including when min is greater than max.
    /// </summary>
    /// <param name="min"> The minimum key</param>
    /// <param name="max">The maximum key</param>
    /// <returns></returns>
    public List<int> RangeSearch(int min, int max)
    {
        throw new NotImplementedException();
    }

    
}


