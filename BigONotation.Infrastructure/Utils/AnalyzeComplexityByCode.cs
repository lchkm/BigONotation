using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Collections.Generic;

namespace BigONotation.Infrastructure.Utils;

public class AnalyzeComplexityByCode : CSharpSyntaxWalker
{
    public List<SyntaxNode> GetDescendantNodesOfAlgorithm(string algorithm) => CSharpSyntaxTree
        .ParseText(algorithm)
        .GetRoot()
        .DescendantNodes()
        .ToList();

    
    
}