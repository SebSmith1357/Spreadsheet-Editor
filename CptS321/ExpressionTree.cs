// <copyright file="ExpressionTree.cs" company="Sebastian Smith-11623369">
// Copyright (c) { companyName }. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CptS321
{
    /// <summary>
    /// ExpressionTree class.
    /// </summary>
    public class ExpressionTree
    {
        /// <summary>
        /// An OperatorNodeFactory to produce desired operator nodes.
        /// </summary>
        private OperatorNodeFactory operatorNodeFactory = new OperatorNodeFactory();

        /// <summary>
        /// The tree's root node.
        /// </summary>
        private ExpressionTreeNode root;

        /// <summary>
        /// Dictionary for variables' values.
        /// </summary>
        private Dictionary<string, double> variables;

        /// <summary>
        /// The list of operators.
        /// </summary>
        private List<char> operatorList;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpressionTree"/> class.
        /// </summary>
        /// <param name="expression">expression string.</param>
        public ExpressionTree(string expression) // This works for expressions with one type of operator. The professor said that this is fine.
        {
            this.root = null;
            this.operatorList = this.operatorNodeFactory.GetOperators();
            this.variables = new Dictionary<string, double>();
            if (this.IsValidExpression(expression))
            {
                this.root = this.Build(expression);
            }
            else
            {
                throw new Exception("ERROR: Invalid expression");
            }
        }

        /// <summary>
        /// Function for evaluation expressions.
        /// </summary>
        /// <returns>The evaluated value as a double.</returns>
        public double Evaluate()
        {
            if (this.root == null)
            {
                return 0;
            }

            try
            {
                return this.root.Evaluate();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Get variable list function.
        /// </summary>
        /// <returns>The list of variable strings.</returns>
        public List<string> GetVariables()
        {
            return new List<string>(this.variables.Keys);
        }

        /// <summary>
        /// SetVariable function.
        /// </summary>
        /// <param name="variableName">The name of the variable.</param>
        /// <param name="variableValue">The value for the variable.</param>
        public void SetVariable(string variableName, double variableValue)
        {
            if (!this.variables.ContainsKey(variableName))
            {
                this.variables.Add(variableName, variableValue);
            }
            else
            {
                this.variables[variableName] = variableValue;
            }
        }

        /// <summary>
        /// Breaks an expression string into a list of components.
        /// </summary>
        /// <param name="expression">The whole expression string.</param>
        /// <returns>The shunting yard-created list of expression components.</returns>
        public List<string> ShuntingYardAlgorithm(string expression)
        {
            List<string> postfixExpression = new List<string>();
            Stack<char> operators = new Stack<char>();
            int operandStart = -1;
            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];
                if (this.IsOperatorOrParenthesis(c))
                {
                    // 1. If the incoming symbol is an operator and we had an operand started, then this is the end of the operand (to handle variables with multiple characters)
                    if (operandStart != -1)
                    {
                        string operand = expression.Substring(operandStart, i - operandStart);
                        postfixExpression.Add(operand);
                        operandStart = -1;
                    }

                    // 2. If the incoming symbol is a left parenthesis, push it on the stack.
                    if (this.IsLeftParenthesis(c))
                    {
                        operators.Push(c);
                    }

                    // 3. If the incoming symbol is a right parenthesis, discard the right parenthesis, pop and print the stack symbols until you see a left parenthesis, pop the left parenthesis and discart it.
                    else if (this.IsRightParenthesis(c))
                    {
                        char op = operators.Pop();
                        while (!this.IsLeftParenthesis(op))
                        {
                            postfixExpression.Add(op.ToString());
                            op = operators.Pop();
                        }
                    }

                    // 4. If the incoming symbol is an operator and the stack is empty or contains a left parenthesis on top, push the incoming operator onto the stack.
                    else if (this.operatorNodeFactory.IsOperator(c))
                    {
                        if (operators.Count == 0 || this.IsLeftParenthesis(operators.Peek()))
                        {
                            operators.Push(c);
                        }

                        // 5. If the incoming symbol is an operator and has either higher precedence than the operator on top of the stack or the same precedence as the operator on the top of the stack and its right associative--push it on the stack.
                        else if (this.IsHigherPrecedence(c, operators.Peek())
                            || (this.IsSamePrecedence(c, operators.Peek()) && this.IsRightAssociative(c)))
                        {
                            operators.Push(c);
                        }

                        // 6. If the incoming symbol is an operator and has either lower precedence than the operator on the top of the stack, or has the same precedence as the operator on the top of the stack and is left associative--continue to pop the stack until this is not true. Then, push the incoming operator.
                        else if (this.IsLowerPrecedence(c, operators.Peek())
                            || (this.IsSamePrecedence(c, operators.Peek()) && this.IsLeftAssociative(c)))
                        {
                            do
                            {
                                char op = operators.Pop();
                                postfixExpression.Add(op.ToString());
                            }
                            while ((operators.Count > 0 && (this.IsLowerPrecedence(c, operators.Peek()) || (this.IsSamePrecedence(c, operators.Peek()) && this.IsLeftAssociative(c)))) && !this.IsLeftParenthesis(operators.Peek()));
                            operators.Push(c);
                        }
                    }
                }
                else if (operandStart == -1)
                {
                    operandStart = i;
                }
            }

            if (operandStart != -1)
            {
                postfixExpression.Add(expression.Substring(operandStart, expression.Length - operandStart)); // Adds the last operand to the postfix expression.
                operandStart = -1;
            }

            while (operators.Count > 0)
            {
                postfixExpression.Add(operators.Pop().ToString()); // Adds the operators on the stack to the postfix expression.
            }

            return postfixExpression;
        }

        /// <summary>
        /// Returns true if parameter expression is valid; false otherwise.
        /// </summary>
        /// <param name="expression">Expression to be checked.</param>
        /// <returns>True only if the expression is valid.</returns>
        private bool IsValidExpression(string expression)
        {
            if (this.HasMatchingParentheses(expression) == false)
            {
                return false; // Returns false if the expression's parentheses do not match.
            }
            else if (this.AlternatingOperationsAndOperands(expression) == false)
            {
                return false; // Returns false if the expression's operations and operands do not match.
            }
            else
            {
                return true; // Returns true if no problems were found with the expression.
            }
        }

        /// <summary>
        /// Returns true if input expression string has corresponding operators and operands; false otherwise.
        /// </summary>
        /// <param name="expression">Expression to be checked parameter.</param>
        /// <returns>True if the expression has corresponding operators and operands; false otherwise.</returns>
        private bool AlternatingOperationsAndOperands(string expression)
        {
            if (expression.Length == 0)
            {
                return true;
            }

            if (this.IsOperator(expression[0]) || this.IsOperator(expression[expression.Length - 1]))
            {
                return false; // Returns false if the last character in the expression or the first character in the expression are operators.
            }

            bool wasOperatorLast = true; // Tells if the last char before expression[i] or preceding parenthesis was an operator.
            bool wasLastCharParenthesis = false; // Tells if the char at expression[i-1] was a parenthesis.

            // Iterates through the expression and returns false if there are two consecutive expressions.
            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];
                if (this.IsLeftParenthesis(c) || this.IsRightParenthesis(c))
                {
                    wasLastCharParenthesis = true;
                }
                else if (this.IsOperator(expression[i]) && wasOperatorLast == true)
                {
                    return false; // Returns false if both expression entry at index i and the one before it are operators.
                }
                else if (this.IsOperator(expression[i]))
                {
                    wasLastCharParenthesis = false;
                    wasOperatorLast = true;
                }
                else if (wasLastCharParenthesis && !wasOperatorLast)
                {
                    return false; // Returns false if there was no operator preceding parentheses which may have preceded expression[i].
                }
                else
                {
                    wasLastCharParenthesis = false;
                    wasOperatorLast = false;
                }
            }

            if (wasOperatorLast == false)
            {
                return true; // Returns true if operators correlate to operands.
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Returns true if input expression string has matching parentheses.
        /// </summary>
        /// <param name="expression">Expression to be checked parameter.</param>
        /// <returns>True if the expression has matching parentheses; false otherwise.</returns>
        private bool HasMatchingParentheses(string expression)
        {
            int leftParenthesesCount = 0, rightParenthesesCount = 0;

            // Iterates through the string to count left perentheses and right parentheses.
            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];
                if (this.IsLeftParenthesis(c))
                {
                    leftParenthesesCount++;
                }
                else if (this.IsRightParenthesis(c))
                {
                    rightParenthesesCount++;
                    if (rightParenthesesCount > leftParenthesesCount)
                    {
                        return false; // Returns false if there is a right parenthesis to the left of a left parenthesis; this should not be possbible.
                    }
                }
            }

            if (leftParenthesesCount == rightParenthesesCount)
            {
                return true; // Returns true if the number of left parentheses is equal to the number of right parentheses.
            }
            else
            {
                return false; // Returns false if the number of left parentheses is not equal to the number of right parentheses.
            }
        }

        /// <summary>
        /// Checks if an operator is right associative.
        /// </summary>
        /// <param name="c">Operator char.</param>
        /// <returns>True if the operator is right associative.</returns>
        private bool IsRightAssociative(char c)
        {
            OperatorNode.Associative associativity = this.operatorNodeFactory.GetAssociativity(c);
            if (associativity == OperatorNode.Associative.Right)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if an operator is left associative.
        /// </summary>
        /// <param name="c">Operator char.</param>
        /// <returns>True if the operator is left associative.</returns>
        private bool IsLeftAssociative(char c)
        {
            OperatorNode.Associative associativity = this.operatorNodeFactory.GetAssociativity(c);
            if (associativity == OperatorNode.Associative.Left)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the first operator's precedence is lower than the second.
        /// </summary>
        /// <param name="c">First operator char.</param>
        /// <param name="op">Second operator char.</param>
        /// <returns>True if the first precedence is lower than the second.</returns>
        private bool IsLowerPrecedence(char c, char op)
        {
            int cPrec, opPrec;
            cPrec = this.operatorNodeFactory.GetPrecedence(c);
            opPrec = this.operatorNodeFactory.GetPrecedence(op);
            if (cPrec > opPrec)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the first operator's precedence is higher than the second.
        /// </summary>
        /// <param name="c">First operator char.</param>
        /// <param name="op">Second operator char.</param>
        /// <returns>True if the first precedence is higher than the second.</returns>
        private bool IsHigherPrecedence(char c, char op)
        {
            int cPrec, opPrec;
            cPrec = this.operatorNodeFactory.GetPrecedence(c);
            opPrec = this.operatorNodeFactory.GetPrecedence(op);
            if (cPrec < opPrec)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the first operator's precedence is equal to the second's.
        /// </summary>
        /// <param name="c">First operator char.</param>
        /// <param name="op">Second operator char.</param>
        /// <returns>True if the first precedence is equal to the second's.</returns>
        private bool IsSamePrecedence(char c, char op)
        {
            int cPrecedence, opPrecedence;
            cPrecedence = this.operatorNodeFactory.GetPrecedence(c);
            opPrecedence = this.operatorNodeFactory.GetPrecedence(op);
            if (cPrecedence == opPrecedence)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Builds the ExpressionTreeNode based on the expression.
        /// </summary>
        /// <param name="expression">Expression string.</param>
        /// <returns>ExpressionTreeNode based on the expression.</returns>
        private ExpressionTreeNode Build(string expression)
        {
            Stack<ExpressionTreeNode> nodes = new Stack<ExpressionTreeNode>();
            var postfixExpression = this.ShuntingYardAlgorithm(expression);
            if (postfixExpression.Count == 0)
            {
                return null;
            }

            // Iterates through the nodes stack and creates nodes accordingly.
            foreach (var item in postfixExpression)
            {
                if (item.Length == 1 && this.IsOperatorOrParenthesis(item[0]))
                {
                    OperatorNode node = this.operatorNodeFactory.CreateOperatorNode(item[0]); // Creates operator node if list member is an operator.
                    node.Right = nodes.Pop();
                    node.Left = nodes.Pop();
                    nodes.Push(node);
                }
                else
                {
                    double num = 0.0;
                    if (double.TryParse(item, out num))
                    {
                        nodes.Push(new ConstantNode(num)); // Pushes a ConstantNode onto the node stack if the list member can be parsed.
                    }
                    else
                    {
                        this.variables.Add(item, 0);
                        nodes.Push(new VariableNode(item, ref this.variables)); // Pushes a VariableNode onto the node stack if the list member cannot be parsed.
                    }
                }
            }

            if (nodes.Count != 0)
            {
                return nodes.Pop(); // Returns the node stack's top if there is at least one node in the stack.
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Returns true of the input char is an operator or parenthesis.
        /// </summary>
        /// <param name="c">Input char.</param>
        /// <returns>True if the char is an operator or parenthesis.</returns>
        private bool IsOperatorOrParenthesis(char c)
        {
            if (this.operatorList.Contains(c) || c == '(' || c == ')')
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Returns true of the input char is an operator.
        /// </summary>
        /// <param name="c">Input char.</param>
        /// <returns>True if the char is an operator.</returns>
        private bool IsOperator(char c)
        {
            if (this.operatorList.Contains(c))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Returns true of the input char is a left parenthesis.
        /// </summary>
        /// <param name="c">The character to be checked.</param>
        /// <returns>True if the character is a left parenthesis.</returns>
        private bool IsLeftParenthesis(char c)
        {
            if (c == '(')
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Returns true of the input char is a right parenthesis.
        /// </summary>
        /// <param name="c">The character to be checked.</param>
        /// <returns>True if the character is a right parenthesis.</returns>
        private bool IsRightParenthesis(char c)
        {
            if (c == ')')
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
