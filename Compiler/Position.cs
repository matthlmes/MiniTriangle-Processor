namespace Compiler
{
    /// <summary>
    /// A position in a file
    /// </summary>
    public class Position
    {
        /// <summary>
        /// The line number (starting from 1)
        /// </summary>
        public int Line { get; }

        /// <summary>
        /// The column number (position in the line, starting from 1)
        /// </summary>
        public int Column { get; }

        /// <summary>
        /// Creates a new position
        /// </summary>
        /// <param name="line">The line number (1-based)</param>
        /// <param name="column">The column number (1-based)</param>
        public Position(int line, int column)
        {
            Line = line;
            Column = column;
        }

        /// <summary>
        /// Returns a string representation of the position, e.g., "Line 3, Column 5"
        /// </summary>
        public override string ToString()
        {
            return $"Line {Line}, Column {Column}";
        }
    }
}