namespace Console;

public class Node<T> where T: class, IComparable<T>
{
    public T Data;
    public Node<T> Right;
    public Node<T> Left;

    public Node(T data)
    {
        Data = data;
    }
    
    public void Add(T newValue)
    {
        if (newValue.CompareTo(Data) < 0)
        {
            if (Left == null)
            {
                Left = new Node<T>(newValue);
            }
            else
            {
                Left.Add(newValue);
            }
        }
        else
        {
            if (Right == null)
            {
                Right = new Node<T>(newValue);
            }
            else
            {
                Right.Add(newValue);
            }
        }
    }
}