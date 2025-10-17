Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks

Public Class TestService
    Implements ITestService

    Public Function TestFunction() As Integer Implements ITestService.TestFunction
        Dim test = 2
        
        TestAsync.GetAwaiter().GetResult()
        
        Dim test2 = 3
    End Function
    
    Public Shared Async Function TestAsync() As Task(Of Integer)
        Await Task.Delay(3000)
        Dim test = 1
        Return 42
        
    End Function
End Class
