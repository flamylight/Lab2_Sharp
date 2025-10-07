using System.Collections;

namespace Console;

public class BinaryTree<T>: IEnumerable<T> where T: class, IComparable<T>
{
    public Node<T> Root;
    
    public void Add(T data)
    {
        if (Root == null)
        {
            Root = new Node<T>(data);
        }

        else
        {
            Root.Add(data);
        }
    }
    
    public void InOrderTraversal(Node<T> node, List<T> result)
    {
        if (node == null)
            return;

        InOrderTraversal(node.Left, result);     
        result.Add(node.Data);                    
        InOrderTraversal(node.Right, result);    
    }

    public IEnumerator<T> GetEnumerator()
    {
        return new RevPostEnumarator<T>(Root);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}