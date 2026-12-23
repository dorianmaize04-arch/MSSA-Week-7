using System;

class Node
{
    public int Value;
    public Node Left;
    public Node Right;

    public Node(int value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Node root = new Node(4);

        root.Left = new Node(2);
        root.Right = new Node(7);
        root.Left.Left = new Node(1);
        root.Left.Right = new Node(3);

        Console.Write("Enter a value to search for: ");
        int val = int.Parse(Console.ReadLine());

        Node result = SearchBST(root, val);

        if (result == null)
        {
            Console.WriteLine("Node not found.");
        }
        else
        {
            Console.WriteLine("Node found!");
            Console.Write("Subtree: ");
            PrintTree(result);
        }
    }

    static Node SearchBST(Node root, int val)
    {
        if (root == null || root.Value == val)
        {
            return root;
        }

        if (val < root.Value)
        {
            return SearchBST(root.Left, val);
        }
        else
        {
            return SearchBST(root.Right, val);
        }
    }

    static void PrintTree(Node root)
    {
        if (root == null)
        {
            return;
        }

        Console.Write(root.Value + " ");

        PrintTree(root.Left);
        PrintTree(root.Right);
    }
}