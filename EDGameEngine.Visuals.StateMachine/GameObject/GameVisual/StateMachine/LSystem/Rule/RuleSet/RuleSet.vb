Imports EDGameEngine.Visuals
''' <summary>
''' A set of rules sharing the same target state.
''' </summary>
Public Class RuleSet
    ''' <summary>
    ''' Rule set.
    ''' </summary>
    Public Property Rules As List(Of IRule)
    ''' <summary>
    ''' The highest-priority rule.
    ''' </summary>
    Public ReadOnly Property First As IRule
        Get
            Return Rules.First
        End Get
    End Property
    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Public Sub New()
        Rules = New List(Of IRule)
    End Sub
    ''' <summary>
    ''' Adds a rule.
    ''' </summary>
    Public Sub Add(rule As IRule)
        Rules.Add(rule)
        Rules.Sort(New RulePriorityCompare)
    End Sub

End Class
