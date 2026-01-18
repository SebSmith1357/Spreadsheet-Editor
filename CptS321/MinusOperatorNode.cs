// <copyright file="MinusOperatorNode.cs" company="Sebastian Smith-11623369">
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
    /// The class for subtraction nodes.
    /// </summary>
    public class MinusOperatorNode : OperatorNode
    {
        /// <summary>
        /// Gets the node's operator char.
        /// </summary>
        public static char Operator => '-';

        /// <summary>
        /// Gets the node's precedence.
        /// </summary>
        public static ushort Precedence => 7;

        /// <summary>
        /// Gets the node's associativity.
        /// </summary>
        public static Associative Associativity => Associative.Left;

        /// <summary>
        /// Evaluates the difference between the children classes' evaluations.
        /// </summary>
        /// <returns>The evaluated difference.</returns>
        public override double Evaluate()
        {
            if (this.Left != null && this.Right != null)
            {
                try
                {
                    return this.Left.Evaluate() - this.Right.Evaluate();
                }
                catch (Exception e)
                {
                    throw e;
                }
            }
            else
            {
                throw new Exception("ERROR: Invalid expression.");
            }
        }
    }
}
