''' <summary>
''' A strongly-typed updatable element.
''' </summary>
Public Interface ITypedUpdateable(Of T)
    ''' <summary>
    ''' Starts.
    ''' </summary>
    Sub Start(target As T)
    ''' <summary>
    ''' Updates.
    ''' </summary>
    Sub Update(target As T)
End Interface