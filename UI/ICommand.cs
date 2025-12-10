namespace Курсова.UI
{
    public interface ICommand
    {
        string Description { get; }
        void Execute();
    }
}