using System.Collections;
namespace Console;

public class RevPostEnumarator<T>: IEnumerator<T> where T : class, IComparable<T>
{
    private readonly List<T> _traversalResult = new(); 
    private int _position = -1;

    public RevPostEnumarator(Node<T> Root)
    {
        Traverse(Root);
    }

    public void Traverse(Node<T> node)
    {
        if (node == null) return;
        
        Traverse(node.Right);
        Traverse(node.Left);
        _traversalResult.Add(node.Data);
    }
    
    public T Current => _traversalResult[_position];
    
    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        _position++;
        return _position < _traversalResult.Count;
    }

    public void Reset()
    {
        _position = -1;
    }

    public void Dispose()
    {
        
    }
}