''' <summary>
''' Base class for behaviours.
''' </summary>
Public MustInherit Class BehaviorBase
    Inherits GameComponentBase
    Implements IBehavior
    Public Overrides Property ComponentType As ComponentType = ComponentType.Behavior
End Class
