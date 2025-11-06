using System.Collections;

namespace tasks;

/// <summary>
/// Interface for an array-based binary tree.
/// </summary>
public interface IArrayBinaryTree<T> : IEnumerable<T>
{
    /// <summary>
    /// Gets the number of nodes in the tree.
    /// </summary>
    int Count { get; }

    /// <summary>
    /// Gets the index of the root.
    /// </summary>
    int RootIndex { get; }

    /// <summary>
    /// Sets the value of the root node.
    /// </summary>
    void SetRoot(T value);

    /// <summary>
    /// Returns the indices of the left and right children for a given parent.
    /// </summary>
    (int leftIndex, int rightIndex) GetChildrenIndices(int parentIndex);

    /// <summary>
    /// Sets the value of the left child of a given parent.
    /// </summary>
    void SetLeftChild(int parentIndex, T value);

    /// <summary>
    /// Sets the value of the right child of a given parent.
    /// </summary>
    void SetRightChild(int parentIndex, T value);

    /// <summary>
    /// Gets the node at the specified index.
    /// </summary>
    T this[int index] { get; }

    /// <summary>
    /// Checks if a node at the specified index exists.
    /// </summary>
    bool Exists(int index);

    /// <summary>
    /// Clears all nodes from the tree.
    /// </summary>
    void Clear();
}

/// <summary>
/// An implementation of a binary tree based on an array.
/// Indices are calculated as:
/// - Left Child: 2 * i + 1
/// - Right Child: 2 * i + 2
/// - Parent: (i - 1) / 2
/// </summary>
public class ArrayBinaryTree<T> : IArrayBinaryTree<T>
{
    private T?[] _nodes;

    private int _rootIndex;

    private int _count;

    public ArrayBinaryTree(int size = 0)
    {
        if(size < 0)
        {
            size = 0;
        }
        _nodes = new T?[size];
        _count = 0;
    }
    public T this[int index]
    {
        get
        {
            if (!Exists(index))
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"No node with index {index}");
            }
            return _nodes[index]!;
        }
        set
        {
            if (EqualityComparer<T>.Default.Equals(value, default))
            {
                throw new ArgumentNullException("value");
            }
            if (index < 0 || index >= _nodes.Length)
            {
                throw new IndexOutOfRangeException(nameof(index));
            }
            _nodes[index] = value;
        }
    }

    public int Count
    {
        get
        {
            return _count;
        }
    }

    public int RootIndex
    {
        get
        {
            return _rootIndex;
        }
    }

    public void Clear()
    {
        for (int i = 0; i < _nodes.Length; i++)
        {
            _nodes[i] = default;
        }
        _count = 0;
    }

    public bool Exists(int index)
    {
        return index >= 0 && index < _nodes.Length && !EqualityComparer<T>.Default.Equals(_nodes[index], default);
    }

    public (int leftIndex, int rightIndex) GetChildrenIndices(int parentIndex)
    {
        if (parentIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(parentIndex));
        }
        return (2 * parentIndex + 1, 2 * parentIndex + 2);
    }

    public IEnumerator<T> GetEnumerator()
    {
        return InOrderTraversal(_rootIndex).GetEnumerator();
    }

    public void SetLeftChild(int parentIndex, T value)
    {
        if (!Exists(parentIndex))
        {
            throw new ArgumentOutOfRangeException(nameof(parentIndex));
        }
        var (left, right) = GetChildrenIndices(parentIndex);

        if (left >= _nodes.Length)
        {
            Array.Resize(ref _nodes, left + 1);
        }
        if (EqualityComparer<T>.Default.Equals(_nodes[left], default))
        {
            _count++;
        }
        _nodes[left] = value;
    }

    public void SetRightChild(int parentIndex, T value)
    {
        if (!Exists(parentIndex))
        {
            throw new ArgumentOutOfRangeException(nameof(parentIndex));
        }
        var (left, right) = GetChildrenIndices(parentIndex);

        if (right >= _nodes.Length)
        {
            Array.Resize(ref _nodes, right + 1);
        }
        if (EqualityComparer<T>.Default.Equals(_nodes[right], default))
        {
            _count++;
        }
        _nodes[right] = value;
    }

    public void SetRoot(T value)
    {
        if (_nodes.Length == 0)
        {
            Array.Resize(ref _nodes, 1);
        }
        _rootIndex = 0;
        if (EqualityComparer<T>.Default.Equals(_nodes[_rootIndex], default))
        {
            _count++;
        }
        _nodes[_rootIndex] = value;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private IEnumerable<T> InOrderTraversal(int index)
    {
        if (index < 0 || index >= _nodes.Length || EqualityComparer<T>.Default.Equals(_nodes[index], default))
        {
            yield break;
        }
        var (left, right) = GetChildrenIndices(index);
        //left subtree
        foreach (var v in InOrderTraversal(left))
        {
            yield return v;
        }
        //current (sub)root
        yield return _nodes[index];
        //right subtree
        foreach (var v in InOrderTraversal(right))
        {
            yield return v;
        }
    }
}



