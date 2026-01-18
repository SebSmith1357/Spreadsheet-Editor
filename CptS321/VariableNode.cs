// <copyright file="VariableNode.cs" company="Sebastian Smith-11623369">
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
    /// Variable node class.
    /// </summary>
    public class VariableNode : ExpressionTreeNode
    {
        /// <summary>
        /// The variable name.
        /// </summary>
        private readonly string name;

        /// <summary>
        /// The variable node's value dictionary.
        /// </summary>
        private Dictionary<string, double> variables;

        /// <summary>
        /// Initializes a new instance of the <see cref="VariableNode"/> class.
        /// </summary>
        /// <param name="name">The variable name.</param>
        /// <param name="variables">The variables list parameter.</param>
        public VariableNode(string name, ref Dictionary<string, double> variables)
        {
            this.name = name;
            this.variables = variables;
        }

        /// <summary>
        /// The Eval function for variable nodes.
        /// </summary>
        /// <returns>The value of the node.</returns>
        public override double Evaluate()
        {
            return this.variables[this.name];
        }
    }
}