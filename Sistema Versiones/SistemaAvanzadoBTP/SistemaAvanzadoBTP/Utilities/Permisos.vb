''' <summary>
''' Único lugar del sistema donde se define qué rol puede acceder a qué módulo.
''' Si en el futuro agregan un módulo nuevo (ej. Facturación) o cambian quién
''' puede ver qué, se ajusta AQUÍ y no hay que tocar las vistas.
''' </summary>
Public Class Permisos

    ''' <summary>Lista de roles válidos, usada para llenar el selector en UsuarioEditarView.</summary>
    Public Shared ReadOnly RolesDisponibles As String() = {"Gerente", "RecursosHumanos", "Cajero"}

    ''' <summary>El Gerente tiene acceso total al sistema, sin excepción.</summary>
    Public Shared Function EsGerente(rol As String) As Boolean
        Return String.Equals(rol, "Gerente", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Quién puede ver y gestionar el módulo de Clientes.</summary>
    Public Shared Function PuedeGestionarClientes(rol As String) As Boolean
        Return EsGerente(rol)
    End Function

    ''' <summary>Quién puede ver Clientes en modo solo lectura (ej. el Cajero al facturar).</summary>
    Public Shared Function PuedeVerClientes(rol As String) As Boolean
        Return EsGerente(rol) OrElse String.Equals(rol, "Cajero", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Quién puede gestionar el módulo de Empleados (contratar/despedir, etc).</summary>
    Public Shared Function PuedeGestionarEmpleados(rol As String) As Boolean
        Return EsGerente(rol) OrElse String.Equals(rol, "RecursosHumanos", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Solo el Gerente puede crear/editar/desactivar cuentas de Usuarios.</summary>
    Public Shared Function PuedeGestionarUsuarios(rol As String) As Boolean
        Return EsGerente(rol)
    End Function

    ''' <summary>Quién puede acceder al módulo de Facturación/Cobro (cuando se construya).</summary>
    Public Shared Function PuedeFacturar(rol As String) As Boolean
        Return EsGerente(rol) OrElse String.Equals(rol, "Cajero", StringComparison.OrdinalIgnoreCase)
    End Function

End Class
