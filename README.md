# Nutanix API XML Inventory Generator
Este proyecto es una herramienta en C# (.NET 8) diseñada para conectar con la API v2.0 de Nutanix Prism Element, extraer información crítica de la infraestructura y consolidarla en un único archivo XML estructurado.

## Funcionalidades
Conexión Segura (y Flexible): Implementa autenticación Basic Auth y manejo de certificados SSL (bypass de certificados auto-firmados para entornos de laboratorio).

Consulta Multi-Endpoint: Realiza peticiones asíncronas a tres áreas clave:

**/clusters**: Datos de salud y versión del AOS.

**/vms**: Listado de máquinas virtuales, estado de energía y recursos.

**/hosts**: Detalle de los nodos físicos e hipervisores.

Procesamiento Asíncrono: Utiliza HttpClient con await para evitar bloqueos durante las llamadas de red.

Mapeo de Datos (POCOs): Deserializa JSON complejos en clases de C# simplificadas y fáciles de leer.

Exportación XML: Genera un archivo Inventario_Nutanix.xml listo para ser importado por otras herramientas o consultado manualmente.

## Estructura del Proyecto
Program.cs: Contiene la lógica principal: configuración del cliente HTTP, bucle de peticiones a la API, deserialización de datos y el motor de exportación XML.

NutanixInventary.cs: Define el modelo de datos. Incluye las clases para Clústeres, VMs y Hosts, además del contenedor global de inventario.

## Requisitos Previos
SDK de .NET 8 o superior.

Acceso de red a un clúster de Nutanix (puerto 9440 por defecto).

Credenciales de administrador (o con permisos de lectura de API).

## Configuración
Dentro de Program.cs, localiza el objeto config para ajustar tus credenciales:

```
var config = new
{
    Ip = "TU_IP_NUTANIX",
    User = "TU_USUARIO",
    Pass = "TU_CONTRASEÑA",
    Port = "9440"
};
```

## Uso
Clona el repositorio o descarga los archivos.

Abre una terminal en la carpeta del proyecto.

Ejecuta el comando:
```
Bash
dotnet run
```

Al finalizar, busca el archivo Inventario_Nutanix.xml en el directorio raíz del proyecto.