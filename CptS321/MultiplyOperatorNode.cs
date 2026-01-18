// <copyright file="MultiplyOperatorNode.cs" company="Sebastian Smith-11623369">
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
    /// The class for multiplication nodes.
    /// </summary>
    public class MultiplyOperatorNode : OperatorNode
    {
        /// <summary>
        /// Gets the node's operator char.
        /// </summary>
        public static char Operator => '*';

        /// <summary>
        /// Gets the node's precedence.
        /// </summary>
        public static ushort Precedence => 6;

        /// <summary>
        /// Gets the node's associtivity.
        /// </summary>
        public static Associative Associativity => Associative.Left;

        /// <summary>
        /// Evaluates the product of the children classes' evaluations.
        /// </summary>
        /// <returns>The evaluated product.</returns>
        public override double Evaluate()
        {
            if (this.Left != null && this.Right != null)
            {
                try
                {
                    return this.Left.Evaluate() * this.Right.Evaluate();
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