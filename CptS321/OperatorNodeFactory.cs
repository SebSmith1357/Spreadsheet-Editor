// <copyright file="OperatorNodeFactory.cs" company="Sebastian Smith-11623369">
// Copyright (c) { companyName }. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CptS321
{
    /// <summary>
    /// OperatorNode factory class.
    /// </summary>
    public class OperatorNodeFactory
    {
        /// <summary>
        /// The operators and classes dictionary.
        /// </summary>
        private Dictionary<char, Type> operators = new Dictionary<char, Type>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OperatorNodeFactory"/> class.
        /// </summary>
        public OperatorNodeFactory()
        {
            this.TraverseAvailableOperators((op, type) => this.operators.Add(op, type)); // Adds all OperatorNode subclasses to the operators dictionary.
        }

        /// <summary>
        /// OnOperator delegate function.
        /// </summary>
        /// <param name="op">Op char.</param>
        /// <param name="type">Operator type.</param>
        private delegate void OnOperator(char op, Type type);

        /// <summary>
        /// Precedence of an operator.
        /// </summary>
        /// <param name="c">Operator char.</param>
        /// <returns>Operator's precedence.</returns>
        public ushort GetPrecedence(char c)
        {
            ushort value = 0;
            if (this.IsOperator(c))
            {
                Type precedenceNode = this.operators[c];
                PropertyInfo propertyInfo = precedenceNode.GetProperty("Precedence"); // Gets the PropertyInfo of the node that correlates to the operator char.
                if (propertyInfo != null)
                {
                    object propertyValue = propertyInfo.GetValue(precedenceNode); // Gets the value of the node.
                    if (propertyValue is ushort)
                    {
                        value = (ushort)propertyValue; // Gets the value to the PropertyInfo value to return.
                    }
                }
            }

            return value; // Returns the OperatorNode's precedence.
        }

        /// <summary>
        /// Precedence of an operator.
        /// </summary>
        /// <param name="c">Operator char.</param>
        /// <returns>Operator class' precedence.</returns>
        public OperatorNode.Associative GetAssociativity(char c)
        {
            OperatorNode.Associative value = OperatorNode.Associative.Left;
            if (this.IsOperator(c))
            {
                Type associativityNode = this.operators[c];
                PropertyInfo propertyInfo = associativityNode.GetProperty("Associativity");
                if (propertyInfo != null)
                {
                    object propertyValue = propertyInfo.GetValue(associativityNode); // Sets an object equal to the node class' associativity.
                    if (propertyValue is OperatorNode.Associative)
                    {
                        value = (OperatorNode.Associative)propertyValue; // Sets the associativity value equal to the node class' associativity.
                    }
                }
            }

            return value; // Returns the node class' associativity.
        }

        /// <summary>
        /// Returns an operator node based on the input operator.
        /// </summary>
        /// <param name="op">Operator parameter.</param>
        /// <returns>Operator node based on the operator parameter.</returns>
        public OperatorNode CreateOperatorNode(char op)
        {
            if (this.operators.ContainsKey(op))
            {
                object operatorNodeObject = System.Activator.CreateInstance(this.operators[op]);
                if (operatorNodeObject is OperatorNode)
                {
                    return (OperatorNode)operatorNodeObject; // Returns an OperatorNode of the type associated with the operator parameter.
                }
            }

            throw new Exception("Unhandled operator");
        }

        /// <summary>
        /// Checks if a char is an operator.
        /// </summary>
        /// <param name="c">The char to be checked.</param>
        /// <returns>True if the char is an operator.</returns>
        public bool IsOperator(char c)
        {
            if (this.operators.ContainsKey(c))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Get operator list function.
        /// </summary>
        /// <returns>The list of operator chars.</returns>
        public List<char> GetOperators()
        {
            return new List<char>(this.operators.Keys);
        }

        /// <summary>
        /// Traverses available operators, comparing them to the input and adding the node to the list appropriately.
        /// </summary>
        /// <param name="onOperator">Input OnOperator.</param>
        private void TraverseAvailableOperators(OnOperator onOperator)
        {
            Type operatorNodeType = typeof(OperatorNode); // Gets the type declaration of OperatorNode.

            // Iterates through all loaded assemblies.
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                // Gets all types that inherit from our OperatorNode class using LINQ.
                IEnumerable<Type> operatorTypes = assembly.GetTypes().Where(type => type.IsSubclassOf(operatorNodeType));

                // Iterate over those subclasses of OperatorNode.
                foreach (var type in operatorTypes)
                {
                    PropertyInfo operatorField = type.GetProperty("Operator"); // For each subclass, retrieve the operator property.
                    if (operatorField != null)
                    {
                        // Get the character of the Operator.
                        object value = operatorField.GetValue(type);
                        if (value is char)
                        {
                            char operatorSymbol = (char)value;
                            onOperator(operatorSymbol, type);
                        }
                    }
                }
            }
        }
    }
}
