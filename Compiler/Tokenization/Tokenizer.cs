using Compiler.IO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Compiler.Tokenization
{
    /// <summary>
    /// A tokenizer for the reader language
    /// </summary>
    public class Tokenizer
    {
        /// <summary>
        /// The error reporter
        /// </summary>
        public ErrorReporter Reporter { get; }

        /// <summary>
        /// The reader getting the characters from the file
        /// </summary>
        private IFileReader Reader { get; }

        /// <summary>
        /// The characters currently in the token
        /// </summary>
        private StringBuilder TokenSpelling { get; } = new StringBuilder();

        /// <summary>
        /// Createa a new tokenizer
        /// </summary>
        /// <param name="reader">The reader to get characters from the file</param>
        /// <param name="reporter">The error reporter to use</param>
        public Tokenizer(IFileReader reader, ErrorReporter reporter)
        {
            Reader = reader;
            Reporter = reporter;
        }

        /// <summary>
        /// Gets all the tokens from the file
        /// </summary>
        /// <returns>A list of all the tokens in the file in the order they appear</returns>
        public List<Token> GetAllTokens()
        {
            List<Token> tokens = new List<Token>();
            Token token = GetNextToken();
            while (token.Type != TokenType.EndOfText)
            {
                tokens.Add(token);
                token = GetNextToken();
            }
            tokens.Add(token);
            Reader.Close();
            return tokens;
        }

        /// <summary>
        /// Scan the next token
        /// </summary>
        /// <returns>True if and only if there is another token in the file</returns>
        private Token GetNextToken()
        {
            // Skip forward over any white spcae and comments
            SkipSeparators();

            // Remember the starting position of the token
            Position tokenStartPosition = Reader.CurrentPosition;

            // Scan the token and work out its type
            TokenType tokenType = ScanToken();

            // Create the token
            Token token = new Token(tokenStartPosition, tokenType, TokenSpelling.ToString());
            Debugger.Write($"Scanned {token}");

            // Report an error if necessary
            if (tokenType == TokenType.Error)
            {
                // Report the error here
                //Reporter.ReportError("Invalid token", Reader.CurrentPosition);
            }

            return token;
        }

        /// <summary>
        /// Skip forward until the next character is not whitespace or a comment
        /// </summary>
        private void SkipSeparators()
        {
            while (Reader.Current == '!' || IsWhiteSpace(Reader.Current))
            {
                if (Reader.Current == '!')
                {
                    // Skip the rest of the line
                    Reader.SkipRestOfLine();
                }
                else
                    Reader.MoveNext();
            }
        }

        /// <summary>
        /// Find the next token
        /// </summary>
        /// <returns>The type of the next token</returns>
        /// <remarks>Sets tokenSpelling to be the characters in the token</remarks>
        private TokenType ScanToken()
        {
            TokenSpelling.Clear();

            if (Reader.Current == default(char))
            {
                // End of file
                TakeIt();
                return TokenType.EndOfText;
            }
            else if (char.IsLetter(Reader.Current))
            {
                // Consume an identifier (letter (letter|digit)*)
                TakeIt();
                while (char.IsLetter(Reader.Current) || char.IsDigit(Reader.Current))
                {
                    TakeIt();
                }

                if (TokenTypes.IsKeyword(TokenSpelling))
                    return TokenTypes.GetTokenForKeyword(TokenSpelling);
                else
                    return TokenType.Identifier;
            }
            else if (char.IsDigit(Reader.Current))
            {
                // Consume an int literal (digit digit*)
                TakeIt();
                while (char.IsDigit(Reader.Current))
                {
                    TakeIt();
                }
                return TokenType.IntLiteral;
            }
            else
            {
                // Use switch for punctuation and operators
                switch (Reader.Current)
                {
                    case ':':
                        TakeIt();
                        if (Reader.Current == '=')
                        {
                            TakeIt();
                            return TokenType.Becomes;
                        }
                        return TokenType.Colon;

                    case '(':
                        TakeIt();
                        return TokenType.LeftBracket;

                    case ')':
                        TakeIt();
                        return TokenType.RightBracket;

                    case ';':
                        TakeIt();
                        return TokenType.Semicolon;

                    case '~':
                        TakeIt();
                        return TokenType.Is;

                    case '\'':
                        // Start of a character literal
                        return ScanCharLiteral();

                    default:
                        if (IsOperator(Reader.Current))
                        {
                            TakeIt();
                            return TokenType.Operator;
                        }

                        // Unknown character -> error
                        TakeIt();
                        return TokenType.Error;
                }
            }
        }

        /// <summary>
        /// Handles character literals of the form 'c'
        /// </summary>
        private TokenType ScanCharLiteral()
        {
            // Opening quote
            TakeIt();

            // Must have one visible character
            if (Reader.Current == '\'' || Reader.Current == default(char))
            {
                // Empty or unterminated literal
                TakeIt();
                return TokenType.Error;
            }

            // Take the character inside
            TakeIt();

            // Must close with another single quote
            if (Reader.Current == '\'')
            {
                TakeIt();
                return TokenType.CharLiteral;
            }

            // If there's more than one character or no closing quote → error
            return TokenType.Error;
        }

        /// <summary>
        /// Appends the current character to the current token then moves to the next character
        /// </summary>
        private void TakeIt()
        {
            TokenSpelling.Append(Reader.Current);
            Reader.MoveNext();
        }

        /// <summary>
        /// Checks whether a character is white space
        /// </summary>
        /// <param name="c">The character to check</param>
        /// <returns>True if and only if c is a whitespace character</returns>
        private static bool IsWhiteSpace(char c)
        {
            return c == ' ' || c == '\t' || c == '\n';
        }

        /// <summary>
        /// Checks whether a character is an operator
        /// </summary>
        /// <param name="c">The character to check</param>
        /// <returns>True if and only if the character is an operator in the language</returns>
        private static bool IsOperator(char c)
        {
            switch (c)
            {
                case '+':
                case '-':
                case '*':
                case '/':
                case '<':
                case '>':
                case '=':
                case '\\':
                    return true;
                default:
                    return false;
            }
        }


    }
}
