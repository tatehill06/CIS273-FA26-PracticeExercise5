namespace PracticeExercise5;

public class BinarySearchTree<T> : IBinarySearchTree<T>
{
    private BinarySearchTreeNode<T>? Root { get; set; }

    public bool IsEmpty => Root == null;

    public int Count {get; private set; }

    public int Height 
    {
       get
        {
            if (IsEmpty)
            {
                return 0;
            }

            else
            {
                return HeightRecursive(Root);
            }
        } 
    }

    private int HeightRecursive( BinarySearchTreeNode<T>? node) 
    {
        // base case:
        if(node == null)
        {
            return -1;
        }

        // recursive case: 
        return 1 + Math.Max(HeightRecursive(node.Left), HeightRecursive(node.Right));
    }

    public void Add(int key, T value)
    {
        if (IsEmpty)
        {
            Root = new BinarySearchTreeNode<T>(key, value);
            Count++;
        }
        else
        {
            //if tree exists
            AddRecursive(key, value, Root); 
        }
    }

    private void AddRecursive(int key, T value, BinarySearchTreeNode<T> parent) 
    {
        if(key == parent.Key)
        {
            parent.Value = value;
            return;
        }

        if(key < parent.Key)
        {
            // look left
            if(parent.Left == null)
            {
                var newNode = new BinarySearchTreeNode<T>(key, value);
                parent.Left = newNode;
                newNode.Parent = parent; 
                Count++;
            }

            // go left
            else
            {
                AddRecursive(key, value, parent.Left);
            }
        }
        else if(key > parent.Key)
        {
            // look right
            if(parent.Right == null)
            {
                var newNode = new BinarySearchTreeNode<T>(key, value);
                parent.Right = newNode;
                newNode.Parent = parent; 
                Count++;
            }

            // go right
            else
            {
                AddRecursive(key, value, parent.Right);
            }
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

        if (nodeToRemove == null)
        {
            throw new KeyNotFoundException();
        }

        Remove(nodeToRemove);
    }

    private void Remove(BinarySearchTreeNode<T> nodeToRemove)
    {
        var parent = nodeToRemove.Parent;

        //case 1: leaf node, remove it
        if(nodeToRemove.Left == null && nodeToRemove.Right == null)
        {
            Count --;

            // is the parent null? if so, this is the root
            if(parent == null)
            {
                Root = null;
                return;
            }

            // is the node a left child
            if(parent.Left == nodeToRemove)
            {
                parent.Left = null;
                return;
            }

            // is the node a right child
            if(parent.Right == nodeToRemove)
            {
                parent.Right = null;
                return;
            }
        }

        // case 2: node with 1 child, promote child to replace parent
        if(nodeToRemove.Left == null || nodeToRemove.Right == null)
        {
            Count--;

            var child = nodeToRemove.Left ?? nodeToRemove.Right!;

            child.Parent = parent;

            if(parent == null)
            {
                Root = child;
                return;
            }

            //node to remove a left child
            if(parent.Left == nodeToRemove)
            {
                parent.Left = child;
            }
            else
            {
                parent.Right = child;
            }

            return;
        }

        //case 3: 2 childrenl find and upgrade the successor

        BinarySearchTreeNode<T> successor = GetNode( NextKey(nodeToRemove.Key).Value);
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
        if(IsEmpty)
        {
            return null;
        }

        return GetNodeRecursive(key, Root);
    }

    private BinarySearchTreeNode<T>? GetNodeRecursive(int key, BinarySearchTreeNode<T>? node) 
    {
        // base case: 
        if(node is null)
        {
            return null;
        }

        // base case: found key
        if(key == node.Key)
        {
            return node;
        }

        // recursive cases
        if(key < node.Key)
        {
            return GetNodeRecursive(key, node.Left);
        }

        else    // key > node.Key
        {
            return GetNodeRecursive(key, node.Right);
        }
    }

    public bool Contains(int key)
    {
        return GetNode(key) != null;
    }

     public List<int> InOrderKeys 
     {
        get 
        {
            var keys = new List<int>();
            InOrderKeysRecursive(Root, keys);
            return keys;
        }
    }

    private void InOrderKeysRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        // base case
        if(node is null)
        {
            return;
        }

        // recursive case
        // left, root, right
        InOrderKeysRecursive(node.Left, keys);
        keys.Add(node.Key);
        InOrderKeysRecursive(node.Right, keys);
    }

    public List<int> PreOrderKeys
    {
        get 
        {
            var keys = new List<int>();
            PreOrderKeysRecursive(Root, keys);
            return keys;
        }
    }
    
    private void PreOrderKeysRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        // base case
        if(node is null)
        {
            return;
        }

        // recursive case
        // root, left, right
        keys.Add(node.Key);
        PreOrderKeysRecursive(node.Left, keys);
        PreOrderKeysRecursive(node.Right, keys);
    }

    public List<int> PostOrderKeys 
    {
        get 
        {
            var keys = new List<int>();
            PostOrderKeysRecursive(Root, keys);
            return keys;
        }
    }

    private void PostOrderKeysRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        // base case
        if(node is null)
        {
            return;
        }

        // recursive case
        // left, right, root
        
        PostOrderKeysRecursive(node.Left, keys);
        PostOrderKeysRecursive(node.Right, keys);
        keys.Add(node.Key);
    }
    
    /* ADVANCED METHODS and PROPERTIES */ 

    public int? MinKey => MinNode(Root)?.Key;

    public int? MaxKey => MaxNode(Root)?.Key;

    public Tuple<int, T>? Min
    {
        get
        {
            if (IsEmpty)
            {
                return null;
            }
            var minNode = MinNode(Root);

            return new Tuple<int, T>(minNode.Key, minNode.Value);
        }
    }

    public Tuple<int, T>? Max 
    {
        get
        {
            if (IsEmpty)
            {
                return null;
            }
            var maxNode = MaxNode(Root);

            return new Tuple<int, T>(maxNode.Key, maxNode.Value);
        }
    }

    public double? MedianKey
    {
        get
        {
            if (IsEmpty)
            {
                return null;
            }

            var keys = InOrderKeys;

            int mid = keys.Count / 2;

            if(keys.Count % 2 == 1)
            {
                return keys[mid];
            }

            return(keys[mid - 1] + keys[mid]) / 2.0;
        }
    }

    private BinarySearchTreeNode<T> MaxNode(BinarySearchTreeNode<T> node)
    {
         // base case: error case of empty tree
        if(node == null)
        {
            return null;
        }

        // base case: this node has no right child
        if(node.Right == null)
        {
            return node;
        }

        return MaxNode(node.Right);
    }

    private BinarySearchTreeNode<T>? MinNode(BinarySearchTreeNode<T> node)
    {
        // base case: error case of empty tree
        if(node == null)
        {
            return null;
        }

        // base case: this node has not left child
        if(node.Left == null)
        {
            return node;
        }

        return MinNode(node.Left);
    }

    public int? NextKey(int key)
    {
        var node = GetNode(key);

        if(node == null)
        {
            throw new KeyNotFoundException();
        }

        // case 1: node has right subtree
        // return min node of that right subtree
        if(node.Right != null)
        {
            return MinNode(node.Right).Key;
        }

        // case 2: no right subtree
        // successor is first ancestor that we reach from its left side
        return NextAncestorRecursive(node)?.Key;

    }

    private BinarySearchTreeNode<T>? NextAncestorRecursive(BinarySearchTreeNode<T> node)
    {
        var parent = node.Parent;

        // base case: node is root, return null
        if(parent == null)
        {
            return null;
        }

        // base case: node is left child, return parent
        if(node == parent.Left)
        {
            return parent;
        }

        // recursive case
        return NextAncestorRecursive(parent);
    }

    public int? PrevKey(int key)
    {
        var node = GetNode(key);

        if(node == null)
        {
            throw new KeyNotFoundException();
        }

        // case 1: node has left subtree
        // return max node of that left subtree
        if(node.Left != null)
        {
            return MaxNode(node.Left).Key;
        }

        // case 2: no left subtree
        // successor is first ancestor that we reach from its right side
        return PrevAncestorRecursive(node)?.Key;
    }

    private BinarySearchTreeNode<T>? PrevAncestorRecursive(BinarySearchTreeNode<T> node)
    {
        var parent = node.Parent;

        // base case: node is root, return null
        if(parent == null)
        {
            return null;
        }

        // base case: node is right child, return parent
        if(node == parent.Right)
        {
            return parent;
        }

        // recursive case
        return PrevAncestorRecursive(parent);
    }

    /// <summary>
    /// Return all keys between min and max (inclusive), in ascending order.
    /// Returns an empty list if no keys match, including when min is greater than max.
    /// </summary>
    /// <param name="min"> The minimum key</param>
    /// <param name="max">The maximum key</param>
    /// <returns></returns>
    /// 
    public List<int> RangeSearch(int min, int max)
    {
        // used google 
        var keys = new List<int>();

        if (min > max)
        {
            return keys;
        }

        foreach(var key in InOrderKeys)
        {
            if(key >= min && key <= max)
            {
                keys.Add(key);
            }
        }
        return keys;
    }
}


