Console.WriteLine("Hello, Union!");
(int, int) x = (1, 2);
Shape s = new Rectangle(3, 4);
var area = s switch 
{
    Rectangle r => r.Width * r.Height,
    Circle c => Math.PI * c.Radius * c.Radius,
};

LinkedList<int> list = new Cons<int>(1, new Cons<int>(2, new Empty<int>()));


public record class None<T>;
public record class Some<T>(T Value);
public union Option<T>(None<T>, Some<T>);

public record Empty<T>;
public record Cons<T>(T Head, LinkedList<T> Tail);
public union LinkedList<T>(Empty<T>, Cons<T>);

public union Any(Any);





public record Rectangle(double Width, double Height);
public record Circle(double Radius);
public union Shape(Rectangle, Circle)
{
    public double Area() => Value switch
    {
        Rectangle r => r.Width * r.Height,
        Circle c => Math.PI * c.Radius * c.Radius,
        _ => 0
    };
}



namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct,
        AllowMultiple = false)]
    public sealed class UnionAttribute : Attribute;

    public interface IUnion
    {
        object? Value { get; }
    }
}
