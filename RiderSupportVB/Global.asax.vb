Imports System
Imports System.Net
Imports System.Runtime.Serialization
Imports System.ServiceModel
Imports System.ServiceModel.Activation
Imports System.Web
Imports System.Web.Routing


Public Class Global_asax
    Inherits HttpApplication

    Private Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Register redirect/rewrite rules
        RegisterRoutes()

        ' Use SystemDefault to not be limited to TLS 1.2 (as the enum does not exist in .Net 4.7.2)
        ' For systems allowing only TLS1.3, we encounter a "Could not create SSL/TLS secure channel". Using systemDefault lets the OS choose the TLS version to use.
        ServicePointManager.SecurityProtocol = SecurityProtocolType.SystemDefault
    End Sub

    ''' <summary>
    ''' Register redirect/rewrite rules
    ''' </summary>
    Private Sub RegisterRoutes()
        RouteTable.Routes.RouteExistingFiles = True

        ' Client Services
        RouteTable.Routes.Add(New ServiceRoute("Test", New CustomServiceHostFactory(), GetType(TestService)))

    End Sub

    Private Sub Application_BeginRequest(sender As Object, e As EventArgs)
        Dim test = 1
    End Sub

    Private Sub Application_EndRequest(sender As Object, e As EventArgs)

    End Sub

    ''' <summary>
    ''' When application error not caught or bubbled up - log event
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        
    End Sub

    ''' <summary>
    ''' When application ends write log as to the reason why it ended
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        
    End Sub
End Class


''' <summary>
''' This class inherits the default WebServiceHostFactory to force the mode of every Service we are creating to :
''' InstanceContextMode.PerCall
''' AspNetCompatibilityRequirementsMode.Allowed
'''
''' We don't need to declare it on top on every service class this way.
''' </summary>
''' <remarks></remarks>
Public Class CustomServiceHostFactory
    Inherits WebServiceHostFactory

    Protected Overrides Function CreateServiceHost(serviceType As System.Type, baseAddresses() As System.Uri) As System.ServiceModel.ServiceHost

        ' Create the standard ServiceHost
        Dim tServiceHost = MyBase.CreateServiceHost(serviceType, baseAddresses)

        ' Get the ServiceBehaviorAttribute to force the InstanceContextMode to PerCall for every service
        Dim tServiceBehavior = tServiceHost.Description.Behaviors.Find(Of ServiceBehaviorAttribute)()
        If tServiceBehavior IsNot Nothing Then tServiceBehavior.InstanceContextMode = InstanceContextMode.PerCall
        Return tServiceHost
    End Function
End Class
    