namespace Exercise2.Abstractions
{
    public interface IUI
    {
        void Print(string message, bool newLine = true);
        string GetInput();
    }
}
