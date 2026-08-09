Imports System.Windows

' El SDK genera solo automáticamente AssemblyTitle, AssemblyProduct y demás a
' partir de las propiedades del .vbproj. ThemeInfo es la única que no genera y
' que WPF sí necesita: dónde buscar los diccionarios de recursos de tema si una
' página o la aplicación no trae los suyos propios.
<Assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)>
