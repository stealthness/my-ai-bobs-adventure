namespace _Scripts.Items
{
    public interface IActionable
    {
        void PerformAction();

        /// <summary>Message shown to the player while this object can be actioned.</summary>
        string GetActionMessage();
    }
}