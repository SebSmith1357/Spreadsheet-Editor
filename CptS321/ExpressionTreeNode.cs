// <copyright file="ExpressionTreeNode.cs" company="Sebastian Smith-11623369">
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
    /// The abstract node class.
    /// </summary>
    public abstract class ExpressionTreeNode
    {
        /// <summary>
        /// The abstract function for evaluating values.
        /// </summary>
        /// <returns>The node's evaluated value.</returns>
        public abstract double Evaluate();
    }
}
