
Public Enum ConnectionType
    WEBSOLUTION = 0
    LMSOFTHOSTING = 1
    TRIAL = 2
    CUSTOM = 3
End Enum

Public Enum AuthenticationType
    NONE = 0
    TLS_EXPLICIT = 1
    TLS_IMPLICIT = 2
    SSL_EXPLICIT = 3
    SSL_IMPLICIT = 4
    SFTP = 5
End Enum

Public Class LMSOFTHostingServer
    Public displayName As String
    Public domain As String

    Public host As String
    Public port As Integer
    Public authType As AuthenticationType

    Public username As String
    Public password As String

    Public defaultFolder As String
    Public remoteDir As String
    Public localDir As String

    Public type As ConnectionType

    Public useFirewall As Short
    Public passiveMode As Short
    Public startPage As String
    Public isLinkedToWcProject As Boolean

    Public creationDate As Date


    Public Sub New()
        displayName = ""
        host = ""
        port = 21
        username = ""
        password = ""
        remoteDir = "/"
        localDir = ""
        useFirewall = 1
        passiveMode = 1
        startPage = ""
        creationDate = New Date(1, 1, 1)
        defaultFolder = "public_html"
        domain = ""
        type = ConnectionType.CUSTOM
        isLinkedToWcProject = False
    End Sub

    'Public Sub New(ByVal p_displayName As String, ByVal p_domain As String, ByVal p_host As String, ByVal p_port As Integer, ByVal p_username As String, ByVal p_password As String, ByVal p_remoteDir As String, ByVal p_localDir As String, ByVal p_type As ConnectionType, ByVal p_creation As Date)
    '    displayName = p_displayName
    '    domain = p_domain

    '    host = p_host
    '    port = p_port

    '    username = p_username
    '    password = p_password

    '    remoteDir = p_remoteDir
    '    localDir = p_localDir

    '    type = p_type

    '    creationDate = p_creation
    'End Sub
    Public Sub DeepCopy(conn As LMSOFTHostingServer)
        displayName = conn.displayName
        host = conn.host
        port = conn.port
        authType = conn.authType
        username = conn.username
        password = conn.password
        remoteDir = conn.remoteDir
        localDir = conn.localDir
        useFirewall = conn.useFirewall
        passiveMode = conn.passiveMode
        startPage = conn.startPage
        creationDate = New Date(conn.creationDate.Year, conn.creationDate.Month, conn.creationDate.Day)
        defaultFolder = conn.defaultFolder
        domain = conn.domain
        type = conn.type
    End Sub

    Public Overrides Function ToString() As String
        Return displayName
    End Function
End Class