using System;

namespace Smart.Monads
{
    public readonly struct Instruction<T> where T : notnull
    {
        private readonly Func<T, bool> _condition;
        private readonly Action<T> _action;

        public Instruction(Func<T, bool> condition, Action<T> action)
        {
            _condition = condition ?? throw new ArgumentNullException(nameof(condition));
            _action = action ?? throw new ArgumentNullException(nameof(action));
        }

        public bool Check(T value) => _condition(value);
        public void Execute(T value) => _action(value);
        public void ExecuteIfTrue(T value)
        {
            if (_condition(value))
                _action(value);
        }
    }

    public static class Instructions
    {
        public static Instruction<string> TrimIfNotEmpty = new(
            str => !string.IsNullOrEmpty(str),
            str => str = str.Trim());

        public static void Test()
        {
            var text = "..";
            TrimIfNotEmpty.ExecuteIfTrue(text);
        }
    }
}
